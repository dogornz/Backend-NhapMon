using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoList.Core.Interfaces;
using TodoList.SharedKernel.Contracts;

namespace TodoList.Web.Controllers;

[Authorize]
[Route("api/tasks")]
public sealed class TasksController(ITaskService taskService) : ApiControllerBase
{
    [HttpPost]
    [ProducesResponseType<TodoTaskResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<TodoTaskResponse>> Create(
        CreateTaskRequest request,
        CancellationToken cancellationToken)
    {
        var task = await taskService.CreateAsync(CurrentUserId, request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<TodoTaskResponse>>> List(
        [FromQuery] TaskListQuery query,
        CancellationToken cancellationToken) =>
        Ok(await taskService.ListAsync(CurrentUserId, query, cancellationToken));

    [HttpGet("overdue")]
    public async Task<ActionResult<IReadOnlyList<TodoTaskResponse>>> Overdue(CancellationToken cancellationToken) =>
        Ok(await taskService.GetOverdueAsync(CurrentUserId, cancellationToken));

    [HttpGet("{id:guid}", Name = nameof(GetById))]
    public async Task<ActionResult<TodoTaskResponse>> GetById(Guid id, CancellationToken cancellationToken) =>
        Ok(await taskService.GetAsync(CurrentUserId, id, cancellationToken));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TodoTaskResponse>> Update(
        Guid id,
        UpdateTaskRequest request,
        CancellationToken cancellationToken) =>
        Ok(await taskService.UpdateAsync(CurrentUserId, id, request, cancellationToken));

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<TodoTaskResponse>> UpdateStatus(
        Guid id,
        UpdateTaskStatusRequest request,
        CancellationToken cancellationToken) =>
        Ok(await taskService.UpdateStatusAsync(CurrentUserId, id, request, cancellationToken));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await taskService.DeleteAsync(CurrentUserId, id, cancellationToken);
        return NoContent();
    }
}
