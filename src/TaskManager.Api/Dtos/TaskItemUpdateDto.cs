using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.Dtos;

/// <summary>
/// Data Transfer Object for updating an existing task item.
/// Used to receive data from the client when updating a task.
/// All fields are optional to support partial updates.
/// </summary>
public class TaskItemUpdateDto
{
    /// <summary>
    /// Updated title of the task. Optional for partial updates.
    /// </summary>
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string? Title { get; set; }

    /// <summary>
    /// Updated description of the task. Optional for partial updates.
    /// </summary>
    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string? Description { get; set; }

    /// <summary>
    /// Updated completion status of the task. Optional for partial updates.
    /// </summary>
    public bool? IsCompleted { get; set; }

    /// <summary>
    /// Updated due date for the task. Optional for partial updates.
    /// </summary>
    public DateTime? DueDate { get; set; }
}

