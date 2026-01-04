using AiTaskPlatform.Application.Interfaces;
using AiTaskPlatform.Domain.Entities;
using AiTaskPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Task = System.Threading.Tasks.Task;

namespace AiTaskPlatform.Infrastructure.Repositories
{
    public class RecommendationRepository : IRecommendationRepository
    {
        private readonly ApplicationDbContext _context;

        public RecommendationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Recommendation recommendation)
        {
            await _context.Recommendations.AddAsync(recommendation);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsForTask(Guid taskId)
        {
            return await _context.Recommendations
                .AnyAsync(r => r.TaskId == taskId);
        }

        public async Task<Recommendation?> GetByTaskIdAsync(Guid taskId)
        {
            return await _context.Recommendations
                .FirstOrDefaultAsync(r => r.TaskId == taskId);
        }
    }
}
