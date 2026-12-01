using System.ComponentModel.DataAnnotations;

namespace TodoList.SharedKernel.Contracts;

public sealed class UserListQuery
{
    [MaxLength(320)]
    public string? Email { get; init; }

    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 20;
}

public sealed class SetUserLockRequest
{
    public bool IsLocked { get; init; }
}

public sealed record AdminUserResponse(
    Guid Id,
    string Email,
    string FullName,
    string Role,
    bool IsLocked,
    DateTimeOffset CreatedAt);

public sealed record AdminStatsResponse(
    long TotalUsers,
    long TotalTasks,
    IReadOnlyDictionary<string, long> TasksByStatus);
