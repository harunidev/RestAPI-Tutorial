namespace TaskManager.Api.Models;

/// <summary>
/// Represents a task item in the task management system.
/// This is the domain entity that will be persisted to the database.
/// </summary>
public class TaskItem
{
    /// <summary>
    /// Unique identifier for the task item.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Title of the task. Required field.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the task. Optional field.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Indicates whether the task has been completed.
    /// Defaults to false when a new task is created.
    /// </summary>
    public bool IsCompleted { get; set; } = false;

    /// <summary>
    /// Optional due date for the task.
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Timestamp indicating when the task was created.
    /// Automatically set by the database.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Timestamp indicating when the task was last updated.
    /// Automatically updated by the database.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

