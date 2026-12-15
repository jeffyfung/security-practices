namespace SecureApi;

// Domain models
public record User(int Id, string Username, string Role, string PasswordHash);
public record Project(int Id, string Name, string Description, int OwnerId);
public record TaskItem(int Id, int ProjectId, string Title, string Status, int AssigneeId);
public record Comment(int Id, int TaskId, int AuthorId, string Body);

// Request/response DTOs
public record LoginRequest(string Username, string Password);
public record LoginResponse(string Token, string Username, string Role);
public record PublicUser(int Id, string Username, string Role);
public record NewProject(string Name, string Description);
public record NewTask(string Title);
public record NewComment(string Body);
