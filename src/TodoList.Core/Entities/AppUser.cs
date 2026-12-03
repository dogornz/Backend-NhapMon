namespace TodoList.Core.Entities;

public sealed class AppUser
{
    // Database tự tăng mã này sau mỗi lần thêm người dùng.
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string NormalizedEmail { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
    public bool IsLocked { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public ICollection<TodoTask> Tasks { get; set; } = new List<TodoTask>();
}
