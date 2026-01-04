using AiTaskPlatform.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainEntity = AiTaskPlatform.Domain.Entities;

namespace AiTaskPlatform.Application.Queries
{
    public class QueryHandlers :
        IRequestHandler<GetTasksQuery, IEnumerable<DomainEntity.Task>>,
        IRequestHandler<GetTaskDetailsQuery, DomainEntity.Task?>,
        IRequestHandler<GetRecommendationQuery, DomainEntity.Recommendation?>
    {
        private readonly ITaskRepository _taskRepo;
        private readonly IRecommendationRepository _recRepo;

        public QueryHandlers(ITaskRepository taskRepo, IRecommendationRepository recRepo)
        {
            _taskRepo = taskRepo;
            _recRepo = recRepo;
        }

        public async Task<IEnumerable<DomainEntity.Task>> Handle(GetTasksQuery command, CancellationToken ct)
            => await _taskRepo.GetByUserAsync(command.UserId);
        public async Task<DomainEntity.Task?> Handle(GetTaskDetailsQuery command, CancellationToken ct)
        {
            var task = await _taskRepo.GetByIdAsync(command.TaskId);
            if (task != null && task.UserId != command.UserId) return null;
            return task;
        }
        public async Task<DomainEntity.Recommendation?> Handle(GetRecommendationQuery request, CancellationToken ct)
        {
            return await _recRepo.GetByTaskIdAsync(request.TaskId);
        }
    }
}