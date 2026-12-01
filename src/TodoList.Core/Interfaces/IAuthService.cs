using TodoList.SharedKernel.Contracts;

namespace TodoList.Core.Interfaces;

public interface IAuthService
{
    Task<AuthenticatedUserResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);
    Task<AuthTokenResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<AuthenticatedUserResponse> GetMeAsync(Guid userId, CancellationToken cancellationToken);
    Task ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken cancellationToken);
}
