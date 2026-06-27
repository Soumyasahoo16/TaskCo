namespace TaskCo.WebAPI.Controllers;

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskCo.Application.Common;
using TaskCo.Application.DTOs.Projects;
using TaskCo.Application.DTOs.Tasks;
using TaskCo.Application.Services;
using TaskCo.Domain.Enums;

[ApiController]
[Route("api/v1/projects")]
[Authorize]
public sealed class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;
    private readonly ITaskService _taskService;

    public ProjectsController(IProjectService projectService, ITaskService taskService)
    {
        _projectService = projectService;
        _taskService = taskService;
    }

    private Guid OwnerId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<IActionResult> CreateProject([FromBody] CreateProjectRequest request)
    {
        var result = await _projectService.CreateProjectAsync(request, OwnerId);
        return StatusCode(201, ApiResponse<ProjectResponse>.Success(result));
    }

    [HttpGet]
    public async Task<IActionResult> GetProjects()
    {
        var result = await _projectService.GetProjectsAsync(OwnerId);
        return Ok(ApiResponse<IReadOnlyList<ProjectResponse>>.Success(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetProject(Guid id)
    {
        var result = await _projectService.GetProjectAsync(id, OwnerId);
        if (result is null)
            return NotFound(ApiResponse<object?>.Fail("Project not found.", "NOT_FOUND"));

        return Ok(ApiResponse<ProjectResponse>.Success(result));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteProject(Guid id)
    {
        var deleted = await _projectService.DeleteProjectAsync(id, OwnerId);
        if (!deleted)
            return NotFound(ApiResponse<object?>.Fail("Project not found.", "NOT_FOUND"));

        return Ok(ApiResponse<object?>.Success(null));
    }

    [HttpPost("{projectId:guid}/tasks")]
    public async Task<IActionResult> CreateTask(Guid projectId, [FromBody] CreateTaskRequest request)
    {
        TaskResponse result;
        try
        {
            result = await _taskService.CreateTaskAsync(projectId, request, OwnerId);
        }
        catch (InvalidOperationException)
        {
            return NotFound(ApiResponse<object?>.Fail("Project not found.", "NOT_FOUND"));
        }

        return StatusCode(201, ApiResponse<TaskResponse>.Success(result));
    }

    [HttpGet("{projectId:guid}/tasks")]
    public async Task<IActionResult> GetTasks(Guid projectId, [FromQuery] TaskPhase? phase)
    {
        var result = await _taskService.GetTasksAsync(projectId, OwnerId, phase);
        return Ok(ApiResponse<IReadOnlyList<TaskResponse>>.Success(result));
    }
}
