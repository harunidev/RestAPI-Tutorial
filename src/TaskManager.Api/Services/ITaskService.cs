using TaskManager.Api.Dtos;
using TaskManager.Api.Models;

namespace TaskManager.Api.Services;

/// <summary>
/// Service interface for task management operations.
/// This abstraction allows for easier testing and future extensibility.
/// </summary>
public interface ITaskService
{
    /// <summary>
    /// Retrieves all task items.
    /// </summary>
    /// <returns>A collection of all task items.</returns>
    Task<IEnumerable<TaskItem>> GetAllTasksAsync();

    /// <summary>
    /// Retrieves a task item by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the task item.</param>
    /// <returns>The task item if found, otherwise null.</returns>
    Task<TaskItem?> GetTaskByIdAsync(int id);

    /// <summary>
    /// Creates a new task item.
    /// </summary>
    /// <param name="createDto">The data transfer object containing task creation data.</param>
    /// <returns>The newly created task item.</returns>
    Task<TaskItem> CreateTaskAsync(TaskItemCreateDto createDto);

    /// <summary>
    /// Updates an existing task item.
    /// </summary>
    /// <param name="id">The unique identifier of the task item to update.</param>
    /// <param name="updateDto">The data transfer object containing updated task data.</param>
    /// <returns>The updated task item if found, otherwise null.</returns>
    Task<TaskItem?> UpdateTaskAsync(int id, TaskItemUpdateDto updateDto);

    /// <summary>
    /// Deletes a task item by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the task item to delete.</param>
    /// <returns>True if the task was deleted, false if it was not found.</returns>
    Task<bool> DeleteTaskAsync(int id);
}

