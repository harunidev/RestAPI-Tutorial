using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.Dtos;
using TaskManager.Api.Models;
using TaskManager.Api.Services;

namespace TaskManager.Api.Controllers;

/// <summary>
/// RESTful API controller for managing task items.
/// Provides endpoints for CRUD operations on tasks.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly ILogger<TasksController> _logger;

    /// <summary>
    /// Initializes a new instance of the TasksController.
    /// </summary>
    /// <param name="taskService">The task service for business logic operations.</param>
    /// <param name="logger">The logger for logging operations.</param>
    public TasksController(ITaskService taskService, ILogger<TasksController> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves all task items.
    /// </summary>
    /// <returns>A list of all task items.</returns>
    /// <response code="200">Returns the list of task items.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TaskItemResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TaskItemResponseDto>>> GetTasks()
    {
        var tasks = await _taskService.GetAllTasksAsync();
        var response = tasks.Select(MapToResponseDto);
        return Ok(response);
    }

    /// <summary>
    /// Retrieves a specific task item by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the task item.</param>
    /// <returns>The task item if found.</returns>
    /// <response code="200">Returns the requested task item.</response>
    /// <response code="404">If the task item is not found.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TaskItemResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskItemResponseDto>> GetTask(int id)
    {
        var task = await _taskService.GetTaskByIdAsync(id);

        if (task == null)
        {
            return NotFound(new { message = $"Task with ID {id} was not found." });
        }

        return Ok(MapToResponseDto(task));
    }

    /// <summary>
    /// Creates a new task item.
    /// </summary>
    /// <param name="createDto">The data for creating a new task item.</param>
    /// <returns>The newly created task item.</returns>
    /// <response code="201">Returns the newly created task item.</response>
    /// <response code="400">If the request data is invalid.</response>
    [HttpPost]
    [ProducesResponseType(typeof(TaskItemResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TaskItemResponseDto>> CreateTask([FromBody] TaskItemCreateDto createDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var task = await _taskService.CreateTaskAsync(createDto);
        var response = MapToResponseDto(task);

        return CreatedAtAction(
            nameof(GetTask),
            new { id = task.Id },
            response);
    }

    /// <summary>
    /// Updates an existing task item.
    /// </summary>
    /// <param name="id">The unique identifier of the task item to update.</param>
    /// <param name="updateDto">The data for updating the task item.</param>
    /// <returns>The updated task item.</returns>
    /// <response code="200">Returns the updated task item.</response>
    /// <response code="400">If the request data is invalid.</response>
    /// <response code="404">If the task item is not found.</response>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(TaskItemResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskItemResponseDto>> UpdateTask(int id, [FromBody] TaskItemUpdateDto updateDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var task = await _taskService.UpdateTaskAsync(id, updateDto);

        if (task == null)
        {
            return NotFound(new { message = $"Task with ID {id} was not found." });
        }

        return Ok(MapToResponseDto(task));
    }

    /// <summary>
    /// Deletes a task item by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the task item to delete.</param>
    /// <returns>No content if the deletion was successful.</returns>
    /// <response code="204">If the task item was successfully deleted.</response>
    /// <response code="404">If the task item is not found.</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var deleted = await _taskService.DeleteTaskAsync(id);

        if (!deleted)
        {
            return NotFound(new { message = $"Task with ID {id} was not found." });
        }

        return NoContent();
    }

    /// <summary>
    /// Maps a TaskItem entity to a TaskItemResponseDto.
    /// This method encapsulates the mapping logic to keep the controller clean.
    /// </summary>
    /// <param name="task">The task item entity to map.</param>
    /// <returns>A TaskItemResponseDto representing the task item.</returns>
    private static TaskItemResponseDto MapToResponseDto(TaskItem task)
    {
        return new TaskItemResponseDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            IsCompleted = task.IsCompleted,
            DueDate = task.DueDate,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }
}

