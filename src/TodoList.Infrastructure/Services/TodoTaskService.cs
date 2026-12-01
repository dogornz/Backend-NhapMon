using Microsoft.EntityFrameworkCore;
using TodoList.Core.Entities;
using TodoList.Core.Interfaces;
using TodoList.Infrastructure.Data;
using TodoList.SharedKernel.Contracts;
using TodoList.SharedKernel.Enums;
using TodoList.SharedKernel.Errors;

namespace TodoList.Infrastructure.Services;

public sealed class TodoTaskService(AppDbContext dbContext) : ITaskService
{
    public async Task<TodoTaskResponse> CreateAsync(
        Guid userId,
        CreateTaskRequest request,
        CancellationToken cancellationToken)
    {
        ValidateDueDate(request.DueDate);
        var now = DateTimeOffset.UtcNow;
        var task = new TodoTask
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Status = request.Status,
            Priority = request.Priority,
            DueDate = request.DueDate,
            CompletedAt = request.Status == TodoStatus.Done ? now : null,
            CreatedAt = now,
            UpdatedAt = now
        };

        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(task);
    }

    public async Task<PagedResult<TodoTaskResponse>> ListAsync(
        Guid userId,
        TaskListQuery query,
        CancellationToken cancellationToken)
    {
        var tasks = dbContext.Tasks.AsNoTracking().Where(task => task.UserId == userId);
        tasks = ApplyFilters(tasks, query);
        var total = await tasks.LongCountAsync(cancellationToken);
        tasks = ApplySort(tasks, query);
        var skip = (long)(query.Page - 1) * query.PageSize;
        List<TodoTask> items = skip > int.MaxValue
            ? []
            : await tasks
                .Skip((int)skip)
                .Take(query.PageSize)
                .ToListAsync(cancellationToken);

        return new PagedResult<TodoTaskResponse>(total, items.Select(ToResponse).ToArray());
    }

    public async Task<TodoTaskResponse> GetAsync(
        Guid userId,
        Guid taskId,
        CancellationToken cancellationToken)
    {
        var task = await GetOwnedTaskAsync(userId, taskId, cancellationToken);
        return ToResponse(task);
    }

    public async Task<TodoTaskResponse> UpdateAsync(
        Guid userId,
        Guid taskId,
        UpdateTaskRequest request,
        CancellationToken cancellationToken)
    {
        var task = await GetOwnedTaskAsync(userId, taskId, cancellationToken);
        var expectedRowVersion = ParseRowVersion(request.RowVersion);
        dbContext.Entry(task).Property(current => current.RowVersion).OriginalValue = expectedRowVersion;

        task.Title = request.Title.Trim();
        task.Description = request.Description?.Trim();
        task.Status = request.Status;
        task.Priority = request.Priority;
        task.DueDate = request.DueDate;
        task.CompletedAt = request.Status == TodoStatus.Done
            ? task.CompletedAt ?? DateTimeOffset.UtcNow
            : null;
        task.UpdatedAt = DateTimeOffset.UtcNow;

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException(
                "Task đã được thay đổi bởi request khác. Hãy tải lại dữ liệu trước khi cập nhật.",
                "CONCURRENCY_CONFLICT");
        }

        return ToResponse(task);
    }

    public async Task<TodoTaskResponse> UpdateStatusAsync(
        Guid userId,
        Guid taskId,
        UpdateTaskStatusRequest request,
        CancellationToken cancellationToken)
    {
        var task = await GetOwnedTaskAsync(userId, taskId, cancellationToken);
        task.Status = request.Status;
        task.CompletedAt = request.Status == TodoStatus.Done
            ? task.CompletedAt ?? DateTimeOffset.UtcNow
            : null;
        task.UpdatedAt = DateTimeOffset.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(task);
    }

    public async Task DeleteAsync(Guid userId, Guid taskId, CancellationToken cancellationToken)
    {
        var task = await GetOwnedTaskAsync(userId, taskId, cancellationToken);
        task.DeleteFlag = true;
        task.UpdatedAt = DateTimeOffset.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TodoTaskResponse>> GetOverdueAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var tasks = await dbContext.Tasks
            .AsNoTracking()
            .Where(task =>
                task.UserId == userId &&
                task.DueDate.HasValue &&
                task.DueDate < now &&
                task.Status != TodoStatus.Done)
            .OrderBy(task => task.DueDate)
            .ToListAsync(cancellationToken);
        return tasks.Select(ToResponse).ToArray();
    }

    private async Task<TodoTask> GetOwnedTaskAsync(
        Guid userId,
        Guid taskId,
        CancellationToken cancellationToken)
    {
        var task = await dbContext.Tasks.SingleOrDefaultAsync(
            current => current.Id == taskId && current.UserId == userId,
            cancellationToken);
        return task ?? throw new NotFoundException("Không tìm thấy task.");
    }

    private static IQueryable<TodoTask> ApplyFilters(IQueryable<TodoTask> tasks, TaskListQuery query)
    {
        if (query.Status.HasValue)
        {
            tasks = tasks.Where(task => task.Status == query.Status.Value);
        }

        if (query.Priority.HasValue)
        {
            tasks = tasks.Where(task => task.Priority == query.Priority.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            var keyword = query.Keyword.Trim();
            tasks = tasks.Where(task => task.Title.Contains(keyword));
        }

        if (query.DueFrom.HasValue)
        {
            tasks = tasks.Where(task => task.DueDate >= query.DueFrom.Value);
        }

        if (query.DueTo.HasValue)
        {
            tasks = tasks.Where(task => task.DueDate <= query.DueTo.Value);
        }

        return tasks;
    }

    private static IOrderedQueryable<TodoTask> ApplySort(IQueryable<TodoTask> tasks, TaskListQuery query)
    {
        var descending = string.Equals(query.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        return (query.SortBy.ToLowerInvariant(), descending) switch
        {
            ("priority", false) => tasks
                .OrderBy(task => task.Priority == TaskPriority.Low ? 0 : task.Priority == TaskPriority.Medium ? 1 : 2)
                .ThenBy(task => task.CreatedAt),
            ("priority", true) => tasks
                .OrderByDescending(task => task.Priority == TaskPriority.Low ? 0 : task.Priority == TaskPriority.Medium ? 1 : 2)
                .ThenByDescending(task => task.CreatedAt),
            ("createdat", false) => tasks.OrderBy(task => task.CreatedAt),
            ("createdat", true) => tasks.OrderByDescending(task => task.CreatedAt),
            (_, false) => tasks.OrderBy(task => task.DueDate).ThenBy(task => task.CreatedAt),
            _ => tasks.OrderByDescending(task => task.DueDate).ThenByDescending(task => task.CreatedAt)
        };
    }

    private static void ValidateDueDate(DateTimeOffset? dueDate)
    {
        if (dueDate < DateTimeOffset.UtcNow)
        {
            throw new ValidationException(
                "DueDate không được ở quá khứ.",
                new Dictionary<string, string[]> { ["dueDate"] = ["DueDate không được ở quá khứ."] });
        }
    }

    private static byte[] ParseRowVersion(string rowVersion)
    {
        try
        {
            var value = Convert.FromBase64String(rowVersion);
            if (value.Length != 8)
            {
                throw new FormatException("RowVersion must be 8 bytes.");
            }

            return value;
        }
        catch (FormatException)
        {
            throw new ValidationException(
                "RowVersion không hợp lệ.",
                new Dictionary<string, string[]> { ["rowVersion"] = ["RowVersion phải là chuỗi Base64 hợp lệ."] });
        }
    }

    private static TodoTaskResponse ToResponse(TodoTask task) =>
        new(
            task.Id,
            task.Title,
            task.Description,
            task.Status,
            task.Priority,
            task.DueDate,
            task.CompletedAt,
            task.CreatedAt,
            task.UpdatedAt,
            Convert.ToBase64String(task.RowVersion));
}
