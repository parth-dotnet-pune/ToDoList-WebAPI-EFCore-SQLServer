using Microsoft.AspNetCore.Mvc;
using ToDoListApi.Models;
using ToDoListApi.Repositories;

namespace ToDoListApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoController : ControllerBase
    {
        private readonly IToDoRepository _repository;

        public ToDoController(IToDoRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ToDoTask>>> GetAllTasks()
        {
            var tasks = await _repository.GetAllAsync();
            return Ok(tasks);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<ToDoTask>> GetTaskById(int id)
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpPost]
        public async Task<ActionResult> AddTask([FromBody] ToDoTask task)
        {
            if (task.EndDate < task.StartDate)
                return BadRequest("EndDate cannot be earlier than StartDate.");

            await _repository.AddAsync(task);
            await _repository.SaveAsync();

            return CreatedAtAction(nameof(GetTaskById), new { id = task.TaskId }, task);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateTask(int id, [FromBody] ToDoTask task)
        {
            if (id != task.TaskId)
                return BadRequest("Task ID mismatch.");

            if (task.EndDate < task.StartDate)
                return BadRequest("EndDate cannot be earlier than StartDate.");

            await _repository.UpdateAsync(task);
            await _repository.SaveAsync();

            return Ok(task);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTask(int id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return NotFound();

            await _repository.DeleteAsync(id);
            await _repository.SaveAsync();

            return NoContent();
        }
    }
}
