using AiTaskPlatform.Application.Interfaces;
using AiTaskPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DomainTask = AiTaskPlatform.Domain.Entities.Task;

namespace AiTaskPlatform.Infrastructure.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ApplicationDbContext _context;

        public TaskRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> AddAsync(DomainTask task)
        {
            await _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();
            return task.Id;
        }

        public async Task<DomainTask?> GetByIdAsync(Guid id)
        {
            return await _context.Tasks
                .Include(t => t.SubTasks)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<DomainTask>> GetByUserAsync(Guid userId)
        {
            return await _context.Tasks
                .Where(t => t.UserId == userId)
                .AsNoTracking() 
                .ToListAsync();
        }
        public async System.Threading.Tasks.Task UpdateAsync(DomainTask task)
        {
            foreach (var subTask in task.SubTasks)
            {
                var entry = _context.Entry(subTask);

                if (entry.State != EntityState.Added)
                {
                    var exists = await _context.SubTasks.AsNoTracking().AnyAsync(s => s.Id == subTask.Id);
                    if (!exists)
                    {
                        entry.State = EntityState.Added;
                    }
                }
            }
            await _context.SaveChangesAsync();
        }
    }
}