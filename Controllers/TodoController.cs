using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Tous les endpoints nécessitent une authentification
    public class TodoController : ControllerBase
    {
        private readonly TodoService _todoService;

        public TodoController(TodoService todoService)
        {
            _todoService = todoService;
        }

        // GET /api/todo — Accessible par Admin ET User
        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<List<TodoItem>>> GetAll()
        {
            var todos = await _todoService.GetAllAsync();
            return Ok(todos);
        }

        // GET /api/todo/{id} — Accessible par Admin ET User
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<TodoItem>> GetById(string id)
        {
            var todo = await _todoService.GetByIdAsync(id);
            if (todo is null)
                return NotFound(new { message = $"Todo avec l'ID '{id}' introuvable." });

            return Ok(todo);
        }

        // POST /api/todo — Admin seulement
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<TodoItem>> Create(TodoItem todo)
        {
            var created = await _todoService.CreateAsync(todo);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT /api/todo/{id} — Admin seulement
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(string id, TodoItem updatedTodo)
        {
            var existing = await _todoService.GetByIdAsync(id);
            if (existing is null)
                return NotFound(new { message = $"Todo avec l'ID '{id}' introuvable." });

            updatedTodo.Id = id;
            await _todoService.UpdateAsync(id, updatedTodo);
            return NoContent();
        }

        // DELETE /api/todo/{id} — Admin seulement
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(string id)
        {
            var existing = await _todoService.GetByIdAsync(id);
            if (existing is null)
                return NotFound(new { message = $"Todo avec l'ID '{id}' introuvable." });

            await _todoService.DeleteAsync(id);
            return NoContent();
        }
    }
}
