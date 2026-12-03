using System.ComponentModel.DataAnnotations;

namespace TodoList.SharedKernel.Contracts;

public sealed class CreateTaskRequest
{
    [Required, MaxLength(200)]
    public string Title { get; init; } = string.Empty;

    [MaxLength(4000)]
    public string? Description { get; init; }

    [RegularExpression(
        "^(Todo|InProgress|Done)$",
        ErrorMessage = "Status chỉ nhận Todo, InProgress hoặc Done.")]
    public string Status { get; init; } = "Todo";

    [RegularExpression(
        "^(Low|Medium|High)$",
        ErrorMessage = "Priority chỉ nhận Low, Medium hoặc High.")]
    public string Priority { get; init; } = "Medium";

    public DateTimeOffset? DueDate { get; init; }
}

public sealed class UpdateTaskRequest
{
    [Required, MaxLength(200)]
    public string Title { get; init; } = string.Empty;

    [MaxLength(4000)]
    public string? Description { get; init; }

    [RegularExpression(
        "^(Todo|InProgress|Done)$",
        ErrorMessage = "Status chỉ nhận Todo, InProgress hoặc Done.")]
    public string Status { get; init; } = "Todo";

    [RegularExpression(
        "^(Low|Medium|High)$",
        ErrorMessage = "Priority chỉ nhận Low, Medium hoặc High.")]
    public string Priority { get; init; } = "Medium";

    public DateTimeOffset? DueDate { get; init; }

    [Required]
    public string RowVersion { get; init; } = string.Empty;
}

public sealed class UpdateTaskStatusRequest
{
    [RegularExpression(
        "^(Todo|InProgress|Done)$",
        ErrorMessage = "Status chỉ nhận Todo, InProgress hoặc Done.")]
    public string Status { get; init; } = "Todo";
}

public sealed class TaskListQuery : IValidatableObject
{
    [RegularExpression(
        "^(Todo|InProgress|Done)$",
        ErrorMessage = "Status chỉ nhận Todo, InProgress hoặc Done.")]
    public string? Status { get; init; }
    [RegularExpression(
        "^(Low|Medium|High)$",
        ErrorMessage = "Priority chỉ nhận Low, Medium hoặc High.")]
    public string? Priority { get; init; }
    [MaxLength(200)]
    public string? Keyword { get; init; }
    public DateTimeOffset? DueFrom { get; init; }
    public DateTimeOffset? DueTo { get; init; }
    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;
    [Range(1, 100)]
    public int PageSize { get; init; } = 20;
    [RegularExpression("^(dueDate|priority|createdAt)$", ErrorMessage = "sortBy chỉ nhận dueDate, priority hoặc createdAt.")]
    public string SortBy { get; init; } = "dueDate";
    [RegularExpression("^(asc|desc)$", ErrorMessage = "sortDirection chỉ nhận asc hoặc desc.")]
    public string SortDirection { get; init; } = "asc";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DueFrom.HasValue && DueTo.HasValue && DueFrom > DueTo)
        {
            yield return new ValidationResult(
                "dueFrom phải nhỏ hơn hoặc bằng dueTo.",
                [nameof(DueFrom), nameof(DueTo)]);
        }
    }
}

public sealed record TodoTaskResponse(
    int Id,
    string Title,
    string? Description,
    string Status,
    string Priority,
    DateTimeOffset? DueDate,
    DateTimeOffset? CompletedAt,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    string RowVersion);

public sealed record PagedResult<T>(long Total, IReadOnlyList<T> Items);
