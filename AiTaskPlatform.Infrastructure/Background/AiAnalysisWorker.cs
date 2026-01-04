using AiTaskPlatform.Application.Interfaces;
using AiTaskPlatform.Domain.Events;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AiTaskPlatform.Infrastructure.Background
{
    public class AiAnalysisWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IBackgroundTaskQueue _queue;

        public AiAnalysisWorker(
            IServiceScopeFactory scopeFactory,
            IBackgroundTaskQueue queue)
        {
            _scopeFactory = scopeFactory;
            _queue = queue;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var taskId = await _queue.DequeueAsync(stoppingToken);

                using var scope = _scopeFactory.CreateScope();

                var taskRepo = scope.ServiceProvider.GetRequiredService<ITaskRepository>();
                var recommendationRepo = scope.ServiceProvider.GetRequiredService<IRecommendationRepository>();
                var aiAnalyzer = scope.ServiceProvider.GetRequiredService<IAiTaskAnalyzer>();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                var task = await taskRepo.GetByIdAsync(taskId);
                if (task == null)
                    continue;

                if (await recommendationRepo.ExistsForTask(task.Id))
                    continue;

                var aiResult = await aiAnalyzer.AnalyzeAsync(task, stoppingToken);

                await recommendationRepo.AddAsync(
                    new Domain.Entities.Recommendation(
                        task.Id,
                        aiResult.PriorityScore,
                        aiResult.RiskLevel));

                await mediator.Publish(
                    new RecommendationGeneratedEvent(
                        task.Id,
                        aiResult.PriorityScore,
                        aiResult.RiskLevel),
                    stoppingToken);
            }
        }
    }
}
