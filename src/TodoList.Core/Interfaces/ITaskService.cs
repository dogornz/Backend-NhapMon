using TodoList.SharedKernel.Contracts;

namespace TodoList.Core.Interfaces;

public interface ITaskService
{
    Task<TodoTaskResponse> CreateAsync(Guid userId, CreateTaskRequest request, CancellationToken cancellationToken);
    Task<PagedResult<TodoTaskResponse>> ListAsync(Guid userId, TaskListQuery query, CancellationToken cancellationToken);
    Task<TodoTaskResponse> GetAsync(Guid userId, Guid taskId, CancellationToken cancellationToken);
    Task<TodoTaskResponse> UpdateAsync(Guid userId, Guid taskId, UpdateTaskRequest request, CancellationToken cancellationToken);
    Task<TodoTaskResponse> UpdateStatusAsync(Guid userId, Guid taskId, UpdateTaskStatusRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid userId, Guid taskId, CancellationToken cancellationToken);
    Task<IReadOnlyList<TodoTaskResponse>> GetOverdueAsync(Guid userId, CancellationToken cancellationToken);
}
