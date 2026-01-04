using AiTaskPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiTaskPlatform.Application.Interfaces
{
    public interface IRecommendationRepository
    {
        System.Threading.Tasks.Task AddAsync(Recommendation recommendation);
        Task<bool> ExistsForTask(Guid taskId);
        Task<Recommendation?> GetByTaskIdAsync(Guid taskId);
    }
}
