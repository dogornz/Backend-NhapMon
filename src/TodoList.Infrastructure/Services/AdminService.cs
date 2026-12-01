using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TodoList.Core.Entities;
using TodoList.Core.Interfaces;
using TodoList.Infrastructure.Data;
using TodoList.SharedKernel.Contracts;
using TodoList.SharedKernel.Errors;
using TodoList.SharedKernel.Enums;

namespace TodoList.Infrastructure.Services;

public sealed class AdminService(AppDbContext dbContext) : IAdminService
{
    public async Task<PagedResult<AdminUserResponse>> ListUsersAsync(
        UserListQuery query,
        CancellationToken cancellationToken)
    {
        var users = dbContext.Users.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(query.Email))
        {
            var email = query.Email.Trim().ToUpperInvariant();
            users = users.Where(user => user.NormalizedEmail.Contains(email));
        }

        var total = await users.LongCountAsync(cancellationToken);
        var skip = (long)(query.Page - 1) * query.PageSize;
        List<AdminUserResponse> items = skip > int.MaxValue
            ? []
            : await users
                .OrderBy(user => user.NormalizedEmail)
                .Skip((int)skip)
                .Take(query.PageSize)
                .Select(user => new AdminUserResponse(
                    user.Id,
                    user.Email,
                    user.FullName,
                    user.Role.ToString(),
                    user.IsLocked,
                    user.CreatedAt))
                .ToListAsync(cancellationToken);

        return new PagedResult<AdminUserResponse>(total, items);
    }

    public async Task SetUserLockAsync(
        Guid adminId,
        Guid userId,
        bool isLocked,
        CancellationToken cancellationToken)
    {
        if (adminId == userId && isLocked)
        {
            throw new ConflictException("Admin không thể tự khoá tài khoản của mình.", "CANNOT_LOCK_SELF");
        }

        var user = await dbContext.Users.SingleOrDefaultAsync(
            candidate => candidate.Id == userId,
            cancellationToken);
        if (user is null)
        {
            throw new NotFoundException("Không tìm thấy người dùng.");
        }

        user.IsLocked = isLocked;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<AdminStatsResponse> GetStatsAsync(CancellationToken cancellationToken)
    {
        var totalUsers = await dbContext.Users.LongCountAsync(cancellationToken);
        var totalTasks = await dbContext.Tasks.LongCountAsync(cancellationToken);
        var groupedCounts = await dbContext.Tasks
            .AsNoTracking()
            .GroupBy(task => task.Status)
            .Select(group => new { Status = group.Key, Count = group.LongCount() })
            .ToListAsync(cancellationToken);
        var counts = Enum.GetValues<TodoStatus>()
            .ToDictionary(status => status.ToString(), _ => 0L);

        foreach (var group in groupedCounts)
        {
            counts[group.Status.ToString()] = group.Count;
        }

        return new AdminStatsResponse(totalUsers, totalTasks, counts);
    }
}

public sealed class AdminSeeder(
    AppDbContext dbContext,
    IPasswordHasher<AppUser> passwordHasher,
    IConfiguration configuration)
{
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var email = configuration["BootstrapAdmin:Email"];
        var password = configuration["BootstrapAdmin:Password"];
        var fullName = configuration["BootstrapAdmin:FullName"];
        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(fullName))
        {
            throw new InvalidOperationException(
                "BootstrapAdmin:Email, BootstrapAdmin:Password và BootstrapAdmin:FullName phải được cấu hình cùng nhau.");
        }

        var normalizedEmail = email.Trim().ToUpperInvariant();
        if (await dbContext.Users.AnyAsync(user => user.NormalizedEmail == normalizedEmail, cancellationToken))
        {
            return;
        }

        var admin = new AppUser
        {
            Id = Guid.NewGuid(),
            Email = email.Trim(),
            NormalizedEmail = normalizedEmail,
            FullName = fullName.Trim(),
            Role = UserRole.Admin,
            CreatedAt = DateTimeOffset.UtcNow
        };
        admin.PasswordHash = passwordHasher.HashPassword(admin, password);
        dbContext.Users.Add(admin);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
