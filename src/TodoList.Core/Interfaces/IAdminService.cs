using TodoList.SharedKernel.Contracts;

namespace TodoList.Core.Interfaces;

public interface IAdminService
{
    Task<PagedResult<AdminUserResponse>> ListUsersAsync(UserListQuery query, CancellationToken cancellationToken);
    Task SetUserLockAsync(Guid adminId, Guid userId, bool isLocked, CancellationToken cancellationToken);
    Task<AdminStatsResponse> GetStatsAsync(CancellationToken cancellationToken);
}
