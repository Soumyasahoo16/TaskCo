namespace TaskCo.WebAPI.Controllers;

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskCo.Application.Common;
using TaskCo.Application.DTOs.Tasks;
using TaskCo.Application.Services;

[ApiController]
[Route("api/v1/tasks")]
[Authorize]
public sealed class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    private Guid OwnerId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTask(Guid id)
    {
        var result = await _taskService.GetTaskAsync(id, OwnerId);
        if (result is null)
            return NotFound(ApiResponse<object?>.Fail("Task not found.", "NOT_FOUND"));

        return Ok(ApiResponse<TaskResponse>.Success(result));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateTask(Guid id, [FromBody] UpdateTaskRequest request)
    {
        var result = await _taskService.UpdateTaskAsync(id, request, OwnerId);
        if (result is null)
            return NotFound(ApiResponse<object?>.Fail("Task not found.", "NOT_FOUND"));

        return Ok(ApiResponse<TaskResponse>.Success(result));
    }

    [HttpPatch("{id:guid}/phase")]
    public async Task<IActionResult> PatchPhase(Guid id, [FromBody] PatchPhaseRequest request)
    {
        var result = await _taskService.PatchPhaseAsync(id, request, OwnerId);
        if (result is null)
            return NotFound(ApiResponse<object?>.Fail("Task not found.", "NOT_FOUND"));

        return Ok(ApiResponse<TaskResponse>.Success(result));
    }
}
