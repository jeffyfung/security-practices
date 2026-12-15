namespace SecureApi;

public interface IDataStore
{
    User? GetUserByUsername(string username);
    User? GetUser(int id);
    IReadOnlyList<User> ListUsers();

    Project? GetProject(int id);
    IReadOnlyList<Project> ListProjects();
    Project AddProject(string name, string description, int ownerId);

    TaskItem? GetTask(int id);
    IReadOnlyList<TaskItem> ListTasks(int projectId);
    TaskItem AddTask(int projectId, string title, int assigneeId);

    IReadOnlyList<Comment> ListComments(int taskId);
    Comment AddComment(int taskId, int authorId, string body);
}

/// <summary>
/// Thread-safe in-memory store seeded with demo data. A real database is introduced
/// in Phase 1 (where SQL injection needs one).
/// </summary>
public sealed class InMemoryDataStore : IDataStore
{
    private readonly List<User> _users = new();
    private readonly List<Project> _projects = new();
    private readonly List<TaskItem> _tasks = new();
    private readonly List<Comment> _comments = new();
    private readonly object _lock = new();
    private int _nextId = 100;

    public InMemoryDataStore()
    {
        Seed();
    }

    public User? GetUserByUsername(string username) =>
        _users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

    public User? GetUser(int id) => _users.FirstOrDefault(u => u.Id == id);

    public IReadOnlyList<User> ListUsers() => _users.ToList();

    public Project? GetProject(int id) => _projects.FirstOrDefault(p => p.Id == id);

    public IReadOnlyList<Project> ListProjects() => _projects.ToList();

    public Project AddProject(string name, string description, int ownerId)
    {
        lock (_lock)
        {
            var project = new Project(NextId(), name, description, ownerId);
            _projects.Add(project);
            return project;
        }
    }

    public TaskItem? GetTask(int id) => _tasks.FirstOrDefault(t => t.Id == id);

    public IReadOnlyList<TaskItem> ListTasks(int projectId) =>
        _tasks.Where(t => t.ProjectId == projectId).ToList();

    public TaskItem AddTask(int projectId, string title, int assigneeId)
    {
        lock (_lock)
        {
            var task = new TaskItem(NextId(), projectId, title, "Open", assigneeId);
            _tasks.Add(task);
            return task;
        }
    }

    public IReadOnlyList<Comment> ListComments(int taskId) =>
        _comments.Where(c => c.TaskId == taskId).ToList();

    public Comment AddComment(int taskId, int authorId, string body)
    {
        lock (_lock)
        {
            var comment = new Comment(NextId(), taskId, authorId, body);
            _comments.Add(comment);
            return comment;
        }
    }

    private int NextId() => Interlocked.Increment(ref _nextId);

    private void Seed()
    {
        AddUser(1, "admin", "admin", "admin123");
        AddUser(2, "alice", "user", "password123");
        AddUser(3, "bob", "user", "password123");

        var alpha = AddProject("Project Alpha", "Alice's project", 2);
        var beta = AddProject("Project Beta", "Bob's project", 3);

        var task1 = AddTask(alpha.Id, "Design API", 2);
        AddTask(alpha.Id, "Write tests", 2);
        AddTask(beta.Id, "Setup CI", 3);

        AddComment(task1.Id, 2, "Initial design notes.");
    }

    private void AddUser(int id, string username, string role, string password) =>
        _users.Add(new User(id, username, role, PasswordHasher.Hash(password)));
}
