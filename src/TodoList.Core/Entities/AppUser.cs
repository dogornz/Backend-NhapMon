using TodoList.SharedKernel.Enums;

namespace TodoList.Core.Entities;

public sealed class AppUser
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string NormalizedEmail { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.User;
    public bool IsLocked { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public ICollection<TodoTask> Tasks { get; set; } = new List<TodoTask>();
}
