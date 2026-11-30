using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/todos")]
public class TodoController : ControllerBase
{
    private readonly ITodoService _todos;

    public TodoController(ITodoService todos) => _todos = todos;

    [HttpGet]
    public IEnumerable<TodoItem> GetAll() => _todos.GetAll();

    [HttpGet("{id:int}")]
    public ActionResult<TodoItem> Get(int id) =>
        _todos.Get(id) is { } item ? item : NotFound();

    [HttpPost]
    public ActionResult<TodoItem> Add([FromBody] string title)
    {
        try
        {
            var item = _todos.Add(title);
            return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id:int}/complete")]
    public IActionResult Complete(int id) => _todos.Complete(id) ? NoContent() : NotFound();

    [HttpGet("export")]
    public ContentResult Export() => Content(_todos.Export(), "application/json");
}
