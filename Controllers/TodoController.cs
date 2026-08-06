using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.VisualBasic;
using TodoAPI.Data;
using TodoAPI.DTOs;
using TodoAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace TodoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TodoController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTodo(TodoDto tododto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var user = await _context.Users.FindAsync(tododto.Userid);

            if (user == null)
            {
                return BadRequest("Invalid UserId.");
            }

            var todo = new Todo
            {
                Title = tododto.Title,
                Description = tododto.Description,
                Duedate = tododto.Duedate,
                Priority = tododto.Priority,
                Userid = tododto.Userid,
                Status = false,
                Createdate = DateTime.Now
            };

            _context.Todos.Add(todo);
            await _context.SaveChangesAsync();


            return Ok(new
            {
                Message = "Todo created successfully",
                TodoId = todo.TodoId

            });



        }


        [HttpGet]
        public async Task<ActionResult> GetTodo()
        {
            var todos = await _context.Todos.ToListAsync();
            return Ok(todos);
        }

        [HttpGet("{id}")]

        public async Task<ActionResult> GetTodobyId(int id)
        {
            var todos = await _context.Todos.FindAsync(id);

            if (todos == null)
            {
                return NotFound(new
                {
                    Message = $"Todo with Id{id} not found"
                });
            }
            return Ok(todos);
        }

        [HttpPut("{id}")]

        public async Task<ActionResult> UpdateTodo(int id, TodoDto tododto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var todos = await _context.Todos.FindAsync(id);
            if (todos == null)
            {
                return NotFound(new
                {
                    Message = $"Todo with Id{id} not found"
                });
            }

            var user = await _context.Users.FindAsync(tododto.Userid);
            if (user == null)
            {
                return NotFound(new
                {
                    Message = $"Userid not found"
                });
            }

            todos.Title = tododto.Title;
            todos.Description = tododto.Description;
            todos.Priority = tododto.Priority;
            todos.Userid = tododto.Userid;
            todos.Duedate = tododto.Duedate;
            todos.Updateddate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = $"Todo updated successfully"
            });


        }

        [HttpDelete("{id}")]

        public async Task<ActionResult> Deletetodo(int id)
        {
            var todo = await _context.Todos.FindAsync(id);

            if (todo == null)
            {
                return NotFound(new
                {
                    Message = $"todo {id} not found"
                });


            }

            _context.Todos.Remove(todo);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Todo deleted successfully"
            });

        }
        [HttpPatch("{id}/complete")]
        public async Task<IActionResult> MarkTodoAsComplete(int id)
        {
            var todo = await _context.Todos.FindAsync(id);

            if (todo == null)
            {
                return NotFound(new
                {
                    Message = $"Todo with Id {id} not found."
                });
            }

            todo.Status = true;
            todo.Updateddate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Todo marked as completed."
            });
        }
        [HttpGet("test-exception")]
        public IActionResult TestException()
        {
            throw new Exception("This is a test exception.");
        }
    }
}
