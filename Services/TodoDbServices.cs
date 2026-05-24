using App8.Data;
using App8.Models;
using Microsoft.EntityFrameworkCore;

namespace App8.Services
{
    public class TodoDbService
    {
        private readonly AppDbContext _db;

        public TodoDbService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<TodoItem>> GetAllAsync()
            => await _db.TodoItems
                        .OrderByDescending(t => t.CreatedAt)
                        .ToListAsync();

        public async Task AddAsync(string task)
        {
            _db.TodoItems.Add(new TodoItem { Task = task });
            await _db.SaveChangesAsync();
        }

        public async Task ToggleAsync(int id)
        {
            var item = await _db.TodoItems.FindAsync(id);
            if (item != null)
            {
                item.IsCompleted = !item.IsCompleted;
                await _db.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var item = await _db.TodoItems.FindAsync(id);
            if (item != null)
            {
                _db.TodoItems.Remove(item);
                await _db.SaveChangesAsync();
            }
        }

        public async Task ClearAllAsync()
        {
            _db.TodoItems.RemoveRange(_db.TodoItems);
            await _db.SaveChangesAsync();
        }
    }
}