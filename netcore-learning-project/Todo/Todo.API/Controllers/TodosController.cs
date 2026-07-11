using Microsoft.AspNetCore.Mvc;
using Todo.Application.DTOs;
using Todo.Domain.Entities;
using Todo.Domain.Interfaces;

namespace TodoCleanArchitecture.Todo.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private readonly ITodoRepository _repository;

    public TodosController(ITodoRepository repository)
    {
        _repository = repository;
    }
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var todos = await _repository.GetAllAsync();
        return Ok(todos);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var todo = await _repository.GetByIdAsync(id);
        if (todo == null)
            return NotFound();
        return Ok(todo);
    }
    [HttpPost]
    public async Task<IActionResult> Create(CreateTodoDto request)
    {
        var todo = new TodoItem
        {
            Title = request.Title,
            IsCompleted = false,
        };
        await _repository.AddAsync(todo);
        return CreatedAtAction(nameof(GetById), new {id=todo.Id}, todo);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        TodoItem todo)
    {
        if (id != todo.Id)
            return BadRequest();

        await _repository.UpdateAsync(todo);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _repository.DeleteAsync(id);

        return NoContent();
    }
}