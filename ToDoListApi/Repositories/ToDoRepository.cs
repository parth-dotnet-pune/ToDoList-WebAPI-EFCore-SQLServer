using Microsoft.EntityFrameworkCore;
using ToDoListApi.Data;
using ToDoListApi.Models;

namespace ToDoListApi.Repositories
{
    public class ToDoRepository : IToDoRepository
    {
        private readonly AppDbContext _context;

        public ToDoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ToDoTask>> GetAllAsync()
        {
            return await _context.ToDoTasks.ToListAsync();
        }

        public async Task<ToDoTask> GetByIdAsync(int id)
        {
            return await _context.ToDoTasks.FindAsync(id);
        }

        public async Task AddAsync(ToDoTask task)
        {
            await _context.ToDoTasks.AddAsync(task);
        }

        public async Task UpdateAsync(ToDoTask task)
        {
            _context.ToDoTasks.Update(task);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(int id)
        {
            var task = await _context.ToDoTasks.FindAsync(id);
            if (task != null)
                _context.ToDoTasks.Remove(task);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
