using AiTaskPlatform.Application.Interfaces;
using AiTaskPlatform.Domain.Entities;
using AiTaskPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Task = System.Threading.Tasks.Task;

namespace AiTaskPlatform.Infrastructure.Repositories
{
    public class SubTaskRepository : ISubTaskRepository
    {
        private readonly ApplicationDbContext _context;

        public SubTaskRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(SubTask subTask)
        {
            await _context.SubTasks.AddAsync(subTask);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<SubTask>> GetByTaskIdAsync(Guid taskId)
        {
            return await _context.SubTasks
                .Where(s => s.TaskId == taskId)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}