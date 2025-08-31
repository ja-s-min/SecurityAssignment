using System.Security.Claims;
using api.Entities;
using api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using api.Data; 


namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[EnableRateLimiting("fixed")]
public class TodoController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public TodoController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }


    [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoViewModel>>> GetTodos()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var todos = await _unitOfWork.TodoRepository.GetByUserIdAsync(userId);


            var todoViewModels = todos.Select(t => new TodoViewModel
            {
                Id = t.Id,
                Description = t.Description,

            });

            return Ok(todoViewModels);
        }

[HttpPost]
public async Task<ActionResult<TodoViewModel>> AddTodo(CreateTodoViewModel createTodoViewModel)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var todoItem = new TodoItem
        {
            Description = createTodoViewModel.Description,
            UserId = userId,
        };

        await _unitOfWork.TodoRepository.AddAsync(todoItem);
        var success = await _unitOfWork.Complete();

        if (success)
        {
            var todoViewModel = new TodoViewModel
            {
                Id = todoItem.Id,
                Description = todoItem.Description,

            };
            return StatusCode(201, todoViewModel);
        }

        return BadRequest("Kunde inte lägga till uppgiften.");
    }

[HttpPut("{id}")]

public async Task<ActionResult> UpdateTodo(int id, UpdateToDoViewModel updateToDoViewModel)
{
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
    if (string.IsNullOrEmpty(userId))
    {
        return Unauthorized();
    }
    
  
    var userTodos = await _unitOfWork.TodoRepository.GetByUserIdAsync(userId);
    
    
    var existingTodo = userTodos.FirstOrDefault(t => t.Id == id);
    
    if (existingTodo == null)
    {
        return NotFound();
    }

   
    if (updateToDoViewModel.Description != null)
    {
        existingTodo.Description = updateToDoViewModel.Description;
    }
    
  

    _unitOfWork.TodoRepository.Update(existingTodo);
    var success = await _unitOfWork.Complete();

    if (success)
    {
        return NoContent();
    }

    return BadRequest("Kunde inte uppdatera uppgiften.");
}

    [HttpDelete("{id}")]
    
    public async Task<ActionResult> DeleteTodo(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var todoItems = await _unitOfWork.TodoRepository.GetByUserIdAsync(userId);
        var itemToDelete = todoItems.FirstOrDefault(t => t.Id == id);

        if (itemToDelete == null)
        {
            return NotFound();
        }

        await _unitOfWork.TodoRepository.DeleteAsync(id);
        var success = await _unitOfWork.Complete();

        if (success)
        {
            return NoContent();
        }

        return BadRequest("Kunde inte ta bort uppgiften.");
    }
}