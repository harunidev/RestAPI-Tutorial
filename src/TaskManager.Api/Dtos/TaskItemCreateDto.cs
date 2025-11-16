using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.Dtos;

/// <summary>
/// Data Transfer Object for creating a new task item.
/// Used to receive data from the client when creating a task.
/// </summary>
public class TaskItemCreateDto
{
    /// <summary>
    /// Title of the task. Required field with a maximum length of 200 characters.
    /// </summary>
    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Optional detailed description of the task.
    /// </summary>
    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string? Description { get; set; }

    /// <summary>
    /// Optional due date for the task.
    /// </summary>
    public DateTime? DueDate { get; set; }
}

