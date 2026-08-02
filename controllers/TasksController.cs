using Microsoft.AspNetCore.Mvc;
using TaskManage.DTO;
using TaskManage.Models;
using TaskManage.Services;

namespace TaskManage.Controllers;

[ApiController]
[Route("[controller]")]
[Consumes("application/json")]
[Produces("application/json")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllTasksDTO filters)
    {
        var tasks = await _taskService.GetAllTasksAsync(filters);
        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        try
        {
            var task = await _taskService.GetTaskByIdAsync(id);

            return Ok(task);
        }
        catch (ArgumentException e)
        {
            return BadRequest(e.Message);
        }
        catch (KeyNotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (Exception e)
        {
            Console.WriteLine($"X - Error: {e}");
            return StatusCode(500, "Erro inesperado no lado do servidor.");
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskDTO task)
    {
        try
        {
            var newTask = await _taskService.CreateAsync(task);

            return CreatedAtAction(nameof(GetById), new { Id = newTask.Id }, newTask);
        }
        catch(ArgumentException e)
        {   
            return BadRequest(e.Message);
        }
        catch (Exception e)
        {
            Console.WriteLine($"X - Error: {e.Message}");
            return StatusCode(500, "Erro inesperado no lado do servidor.");
        }
    }

    [HttpPut] 
    public async Task<IActionResult> UpdateAsync([FromBody] UpdateTaskDTO task)
    {
        try
        {
            await _taskService.UpdateAsync(task);

            return Ok();
        }
        catch (KeyNotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch(InvalidOperationException e)
        {
            return BadRequest(e.Message);
        }
        catch (Exception e)
        {
            Console.WriteLine($"X - Error: {e.Message}");
            return StatusCode(500, "Erro inesperado no lado do servidor.");
        }
    }

    [HttpPatch("{id}/concluded")]
    public async Task<IActionResult> ConcludeTaskAsync(int id)
    {
        try
        {
            await _taskService.ConcludeAsync(id);
            return Ok();
        }
        catch (KeyNotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch(InvalidOperationException e)
        {
            return BadRequest(e.Message);
        }
        catch (Exception e)
        {
            Console.WriteLine($"X - Error: {e.Message}");
            return StatusCode(500, "Erro inesperado no lado do servidor.");
        }
    }

    [HttpPatch("{id}/open")]
    public async Task<IActionResult> OpenTaskAsync(int id)
    {
        try
        {
            await _taskService.ReopenAsync(id);
            return Ok();
        }
        catch (KeyNotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch(InvalidOperationException e)
        {
            return BadRequest(e.Message);
        }
        catch (Exception e)
        {
            Console.WriteLine($"X - Error: {e.Message}");
            return StatusCode(500, "Erro inesperado no lado do servidor.");
        }
    }

    [HttpDelete("{id}")] 
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        try
        {   
            await _taskService.DeleteAsync(id);

            return Ok();
        }
        catch (KeyNotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (Exception e)
        {
            Console.WriteLine($"X - Error: {e.Message}");
            return StatusCode(500, "Erro inesperado no lado do servidor.");
        }
    }
}