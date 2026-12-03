namespace TodoList.Core.Entities;

public sealed class TodoTask
{
    // Database tự tăng Id sau khi lưu, ví dụ: 1, 2, 3.
    public int Id { get; set; }
    public int UserId { get; set; }
    // EF Core nạp User khi cần xem thông tin người tạo.
    public AppUser User { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    // Dấu ? nghĩa là trường này có thể không có giá trị.
    public string? Description { get; set; }
    public string Status { get; set; } = "Todo";
    public string Priority { get; set; } = "Medium";
    public DateTimeOffset? DueDate { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public bool DeleteFlag { get; set; }
    // SQL Server cập nhật trường này để phát hiện hai người sửa cùng lúc.
    public byte[] RowVersion { get; set; } = [];
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
