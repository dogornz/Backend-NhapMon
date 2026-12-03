using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoList.Core.Interfaces;
using TodoList.SharedKernel.Contracts;

namespace TodoList.Web.Controllers;

[Authorize(Roles = "Admin")]
[Route("api/admin")]
public sealed class AdminController(IAdminService adminService) : ApiControllerBase
{
    [HttpGet("users")]
    public async Task<ActionResult<PagedResult<AdminUserResponse>>> ListUsers(
        [FromQuery] UserListQuery query,
        CancellationToken cancellationToken) =>
        Ok(await adminService.ListUsersAsync(query, cancellationToken));

    [HttpPut("users/{id:int}/lock")]
    public async Task<IActionResult> SetUserLock(
        int id,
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
