using TodoList.SharedKernel.Contracts;

namespace TodoList.Core.Interfaces;

public interface IAdminService
{
    Task<PagedResult<AdminUserResponse>> ListUsersAsync(UserListQuery query, CancellationToken cancellationToken);
    Task SetUserLockAsync(int adminId, int userId, bool isLocked, CancellationToken cancellationToken);
    Task<AdminStatsResponse> GetStatsAsync(CancellationToken cancellationToken);
}
