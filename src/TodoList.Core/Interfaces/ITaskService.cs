using TodoList.SharedKernel.Contracts;

namespace TodoList.Core.Interfaces;

public interface ITaskService
{
    Task<TodoTaskResponse> CreateAsync(int userId, CreateTaskRequest request, CancellationToken cancellationToken);
    Task<PagedResult<TodoTaskResponse>> ListAsync(int userId, TaskListQuery query, CancellationToken cancellationToken);
    Task<TodoTaskResponse> GetAsync(int userId, int taskId, CancellationToken cancellationToken);
    Task<TodoTaskResponse> UpdateAsync(int userId, int taskId, UpdateTaskRequest request, CancellationToken cancellationToken);
    Task<TodoTaskResponse> UpdateStatusAsync(int userId, int taskId, UpdateTaskStatusRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int userId, int taskId, CancellationToken cancellationToken);
    Task<IReadOnlyList<TodoTaskResponse>> GetOverdueAsync(int userId, CancellationToken cancellationToken);
}
