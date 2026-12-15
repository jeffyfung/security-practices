using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace SecureApi;

public static class Endpoints
{
    public static void MapApiEndpoints(this WebApplication app)
    {
        var store = app.Services.GetRequiredService<IDataStore>();

        app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

        // ---- Auth ----
        app.MapPost("/api/auth/login", (LoginRequest req, IConfiguration cfg) =>
        {
            var user = store.GetUserByUsername(req.Username);
            if (user is null || !PasswordHasher.Verify(req.Password, user.PasswordHash))
            {
                return Results.Unauthorized();
            }

            return Results.Ok(new LoginResponse(CreateToken(user, cfg), user.Username, user.Role));
        });

        // ---- Users ----
        app.MapGet("/api/users", () =>
            Results.Ok(store.ListUsers().Select(ToPublic)))
            .RequireAuthorization("Admin");

        // Authorization boundary: a user may read their own record; only admins may read others.
        app.MapGet("/api/users/{id:int}", (int id, ClaimsPrincipal principal) =>
        {
            var user = store.GetUser(id);
            if (user is null)
            {
                return Results.NotFound();
            }

            var currentId = GetUserId(principal);
            if (currentId != id && !principal.IsInRole("admin"))
            {
                return Results.StatusCode(StatusCodes.Status403Forbidden);
            }

            return Results.Ok(ToPublic(user));
        }).RequireAuthorization();

        // ---- Projects ----
        app.MapGet("/api/projects", () => Results.Ok(store.ListProjects()))
            .RequireAuthorization();

        app.MapPost("/api/projects", (NewProject req, ClaimsPrincipal principal) =>
        {
            var project = store.AddProject(req.Name, req.Description, GetUserId(principal));
            return Results.Created($"/api/projects/{project.Id}", project);
        }).RequireAuthorization();

        // ---- Tasks ----
        app.MapGet("/api/projects/{projectId:int}/tasks", (int projectId) =>
        {
            if (store.GetProject(projectId) is null)
            {
                return Results.NotFound();
            }

            return Results.Ok(store.ListTasks(projectId));
        }).RequireAuthorization();

        // Authorization boundary: only the project owner (or an admin) may create tasks on it.
        app.MapPost("/api/projects/{projectId:int}/tasks",
            (int projectId, NewTask req, ClaimsPrincipal principal) =>
        {
            var project = store.GetProject(projectId);
            if (project is null)
            {
                return Results.NotFound();
            }

            var currentId = GetUserId(principal);
            if (project.OwnerId != currentId && !principal.IsInRole("admin"))
            {
                return Results.StatusCode(StatusCodes.Status403Forbidden);
            }

            var task = store.AddTask(projectId, req.Title, currentId);
            return Results.Created($"/api/projects/{projectId}/tasks/{task.Id}", task);
        }).RequireAuthorization();

        // ---- Comments ----
        app.MapGet("/api/tasks/{taskId:int}/comments", (int taskId) =>
        {
            if (store.GetTask(taskId) is null)
            {
                return Results.NotFound();
            }

            return Results.Ok(store.ListComments(taskId));
        }).RequireAuthorization();

        app.MapPost("/api/tasks/{taskId:int}/comments",
            (int taskId, NewComment req, ClaimsPrincipal principal) =>
        {
            if (store.GetTask(taskId) is null)
            {
                return Results.NotFound();
            }

            var comment = store.AddComment(taskId, GetUserId(principal), req.Body);
            return Results.Created($"/api/tasks/{taskId}/comments/{comment.Id}", comment);
        }).RequireAuthorization();
    }

    private static int GetUserId(ClaimsPrincipal principal) =>
        int.Parse(principal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

    private static PublicUser ToPublic(User u) => new(u.Id, u.Username, u.Role);

    private static string CreateToken(User user, IConfiguration cfg)
    {
        var jwt = cfg.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
