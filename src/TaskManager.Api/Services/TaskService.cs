using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Dtos;
using TaskManager.Api.Models;
using TaskManager.Api.Persistence;

namespace TaskManager.Api.Services;

/// <summary>
/// Service implementation for task management operations.
/// This service handles business logic and data access for task items.
/// </summary>
public class TaskService : ITaskService
{
    private readonly AppDbContext _context;

    /// <summary>
    /// Initializes a new instance of the TaskService.
    /// </summary>
    /// <param name="context">The database context for data access.</param>
    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<TaskItem>> GetAllTasksAsync()
    {
        return await _context.TaskItems
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<TaskItem?> GetTaskByIdAsync(int id)
    {
        return await _context.TaskItems.FindAsync(id);
    }

    /// <inheritdoc />
    public async Task<TaskItem> CreateTaskAsync(TaskItemCreateDto createDto)
    {
        var taskItem = new TaskItem
        {
            Title = createDto.Title,
            Description = createDto.Description,
            DueDate = createDto.DueDate,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.TaskItems.Add(taskItem);
        await _context.SaveChangesAsync();

        return taskItem;
    }

    /// <inheritdoc />
    public async Task<TaskItem?> UpdateTaskAsync(int id, TaskItemUpdateDto updateDto)
    {
        var taskItem = await _context.TaskItems.FindAsync(id);
        
        if (taskItem == null)
        {
            return null;
        }

        // Only update fields that are provided (partial update support)
        if (updateDto.Title != null)
        {
            taskItem.Title = updateDto.Title;
        }

        if (updateDto.Description != null)
        {
            taskItem.Description = updateDto.Description;
        }

        if (updateDto.IsCompleted.HasValue)
        {
            taskItem.IsCompleted = updateDto.IsCompleted.Value;
        }

        if (updateDto.DueDate.HasValue)
        {
            taskItem.DueDate = updateDto.DueDate;
        }

        taskItem.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return taskItem;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteTaskAsync(int id)
    {
        var taskItem = await _context.TaskItems.FindAsync(id);
        
        if (taskItem == null)
        {
            return false;
        }

        _context.TaskItems.Remove(taskItem);
        await _context.SaveChangesAsync();

        return true;
    }
}

