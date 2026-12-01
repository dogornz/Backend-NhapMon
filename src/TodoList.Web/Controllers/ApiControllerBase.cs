using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TodoList.SharedKernel.Errors;

namespace TodoList.Web.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected Guid CurrentUserId
    {
        get
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(userId, out var parsed)
                ? parsed
                : throw new AppException(401, "UNAUTHENTICATED", "Chưa đăng nhập.");
        }
    }
}
