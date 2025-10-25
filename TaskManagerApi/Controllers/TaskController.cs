using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.Models;
using System.Collections.Generic;
using System.Linq;
using System;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private static List<TaskItem> _tasks = new List<TaskItem>();

    public class AddTaskRequest
    {
        public string Description { get; set; }
    }

    [HttpGet]
    public IActionResult GetTasks()
    {
        return Ok(_tasks);
    }

    [HttpPost]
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

    [HttpPut("{id}")]
    public IActionResult UpdateTask(Guid id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
        {
            return NotFound();
        }

        task.IsCompleted = !task.IsCompleted;
        return Ok(task);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteTask(Guid id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
        {
            return NotFound();
        }

        _tasks.Remove(task);
        return NoContent();
    }
}
