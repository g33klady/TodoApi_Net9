using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class TodoItemsController : ControllerBase
    {
        private readonly TodoContext _context;

        public TodoItemsController(TodoContext context)
        {
            _context = context;
            //comment this out if you don't want the default todo items populating on launch
            if (_context.TodoItems.Count() == 0)
            {
                Utils.InsertBaseTodoItems(_context);
            }
        }

        /// <summary>
        /// Gets a List of all TodoItems
        /// </summary>
        /// <returns>All TodoItems</returns>
        /// <response code="200">Returns a list of all TodoItems</response>
        /// <response code="401">If missing authorization header</response>
        [HttpGet]
        [ProducesResponseType(typeof(List<TodoItem>), 200)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<IEnumerable<TodoItem>>> GetTodoItems()
        {
            if (!Utils.CanAccess(Request.Headers))
            {
                return Unauthorized();
            }
            return await _context.TodoItems.ToListAsync();
        }

        /// <summary>
        /// Gets a single TodoItem by ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Single ToDo Item</returns>
        /// <response code="200">Returns a single TodoItem</response>
        /// <response code="401">If missing authorization header</response>
        /// <response code="404">If TodoItem ID is not found</response>
        [HttpGet("{id}", Name = "GetTodo")]
        [ProducesResponseType(typeof(TodoItem), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<TodoItem>> GetTodoItem(long id)
        {
            if (!Utils.CanAccess(Request.Headers))
            {
                return Unauthorized();
            }
            var todoItem = await _context.TodoItems.FindAsync(id);

            if (todoItem == null)
            {
                return NotFound();
            }

            return todoItem;
        }

        /// <summary>
        /// Updates a single TodoItem; provide ALL fields
        /// </summary>
        /// <remarks>
        /// Sample request:
        /// 
        ///     PUT /Todo/1
        ///     {
        ///         "name": "item1",
        ///         "isComplete": true,
        ///         "dateDue": "12/31/2019"
        ///     }
        /// </remarks>
        /// <param name="id"></param>
        /// <param name="item"></param>
        /// <returns>The updated TodoItem</returns>
        /// <response code="201">Returns the updated TodoItem</response>
        /// <response code="400">If the item is not correctly formed</response>
        /// <response code="401">If missing authorization header</response>
        /// <response code="404">If TodoItem ID is not found</response>
        [HttpPut("{id}")]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> PutTodoItem(long id, TodoItem todoItem)
        {
            if (!Utils.CanAccess(Request.Headers))
            {
                return Unauthorized();
            }
            if (id != todoItem.Id)
            {
                return BadRequest();
            }
            if (todoItem == null)
            {
                return NotFound();
            }
            if (todoItem.Name == "")
            {
                return BadRequest("Name is required.");
            }

            _context.Entry(todoItem).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TodoItemExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        /// <summary>
        /// Creates a single TodoItem
        /// </summary>
        /// <remarks>
        /// Sample request:
        /// 
        ///     POST /Todo
        ///     {
        ///         "name": "item1",
        ///         "isComplete": false,
        ///         "dateDue": "12/31/2019"
        ///     }
        /// </remarks>
        /// <param name="item"></param>
        /// <returns>A newly created TodoItem</returns>
        /// <response code="201">Returns the newly created TodoItem</response>
        /// <response code="400">If the item is not correctly formed</response>
        /// <response code="401">If missing authorization header</response>
        [HttpPost]
        [ProducesResponseType(typeof(TodoItem), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<TodoItem>> PostTodoItem(TodoItem todoItem)
        {
            if (!Utils.CanAccess(Request.Headers))
            {
                return Unauthorized();
            }
            if (!Utils.IsItemNameValid(todoItem))
            {
                return BadRequest("Name is required and must be 1-255 chars long.");
            }
            if (todoItem.DateDue != null)
            {
                if (!Utils.IsItemDateValid(todoItem))
                {
                    return BadRequest("Date must be valid and in the future.");
                }
                todoItem.DateDue = todoItem.DateDue.Date;
            }
            _context.TodoItems.Add(todoItem);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTodoItem), new { id = todoItem.Id }, todoItem);
        }

        /// <summary>
        /// Deletes a single TodoItem by ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <response code="204">If Delete was successful</response>
        /// <response code="401">If missing authorization header</response>
        /// <response code="404">If TodoItem ID is not found</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(401)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteTodoItem(long id)
        {
            if (!Utils.CanAccess(Request.Headers))
            {
                return Unauthorized();
            }
            var todoItem = await _context.TodoItems.FindAsync(id);
            if (todoItem == null)
            {
                return NotFound();
            }

            _context.TodoItems.Remove(todoItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TodoItemExists(long id)
        {
            return _context.TodoItems.Any(e => e.Id == id);
        }
    }
}
