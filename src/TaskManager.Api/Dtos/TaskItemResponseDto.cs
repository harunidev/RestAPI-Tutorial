namespace TaskManager.Api.Dtos;

/// <summary>
/// Data Transfer Object for returning task item data to the client.
/// Used to shape the response data and hide internal implementation details.
/// </summary>
public class TaskItemResponseDto
{
    /// <summary>
    /// Unique identifier for the task item.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Title of the task.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the task.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Indicates whether the task has been completed.
    /// </summary>
    public bool IsCompleted { get; set; }

    /// <summary>
    /// Optional due date for the task.
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Timestamp indicating when the task was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp indicating when the task was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}

