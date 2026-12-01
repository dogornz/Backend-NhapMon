using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoList.Core.Interfaces;
using TodoList.SharedKernel.Contracts;
using TodoList.SharedKernel.Enums;

namespace TodoList.Web.Controllers;

[Authorize(Roles = nameof(UserRole.Admin))]
[Route("api/admin")]
public sealed class AdminController(IAdminService adminService) : ApiControllerBase
{
    [HttpGet("users")]
    public async Task<ActionResult<PagedResult<AdminUserResponse>>> ListUsers(
        [FromQuery] UserListQuery query,
        CancellationToken cancellationToken) =>
        Ok(await adminService.ListUsersAsync(query, cancellationToken));

    [HttpPut("users/{id:guid}/lock")]
    public async Task<IActionResult> SetUserLock(
        Guid id,
        SetUserLockRequest request,
        CancellationToken cancellationToken)
    {
        await adminService.SetUserLockAsync(CurrentUserId, id, request.IsLocked, cancellationToken);
        return NoContent();
    }

    [HttpGet("stats")]
    public async Task<ActionResult<AdminStatsResponse>> Stats(CancellationToken cancellationToken) =>
        Ok(await adminService.GetStatsAsync(cancellationToken));
}
