using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.Models; // Use your model's namespace
using System.Collections.Generic;
using System.Linq;
using System;

[ApiController] // C# Annotation
[Route("api/tasks")] // C# Annotation: This is the base URL
public class TasksController : ControllerBase
{
    // Use a static list for in-memory storage
    private static List<TaskItem> _tasks = new List<TaskItem>();

    // A simple class to handle the POST request body
    public class AddTaskRequest
    {
        public string Description { get; set; }
    }

    // GET: /api/tasks
    [HttpGet] // C# Annotation
    public IActionResult GetTasks()
    {
        return Ok(_tasks);
    }

    // POST: /api/tasks
    [HttpPost] // C# Annotation
    public IActionResult AddTask([FromBody] AddTaskRequest request)
    {
        if (request == null || string.IsNullOrEmpty(request.Description))
        {
            return BadRequest("Description is required.");
        }

        var newTask = new TaskItem
        {
            Id = Guid.NewGuid(),
            Description = request.Description,
            IsCompleted = false
        };

        _tasks.Add(newTask);
        return CreatedAtAction(nameof(GetTasks), new { id = newTask.Id }, newTask);
    }

    // PUT: /api/tasks/{id}
    [HttpPut("{id}")] // C# Annotation
    public IActionResult UpdateTask(Guid id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
        {
            return NotFound();
        }

        task.IsCompleted = !task.IsCompleted; // Toggles the status
        return Ok(task);
    }

    // DELETE: /api/tasks/{id}
    [HttpDelete("{id}")] // C# Annotation
    public IActionResult DeleteTask(Guid id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
        {
            return NotFound();
        }

        _tasks.Remove(task);
        return NoContent(); // 204 Success, no content
    }
}