using AiTaskPlatform.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiTaskPlatform.Application.Commands
{
public class ApplyRecommendationCommandHandler : IRequestHandler<ApplyRecommendationCommand>    {
        private readonly ITaskRepository _taskRepository;
        private readonly IRecommendationRepository _recommendationRepository;
        private readonly ISubTaskRepository _subTaskRepository;

        public ApplyRecommendationCommandHandler(ITaskRepository taskRepository, IRecommendationRepository recommendationRepository, ISubTaskRepository subTaskRepository)
        {
            _taskRepository = taskRepository;
            _recommendationRepository = recommendationRepository;
            _subTaskRepository = subTaskRepository;
        }

        public async Task Handle(ApplyRecommendationCommand command, CancellationToken ct)
        {
            var task = await _taskRepository.GetByIdAsync(command.TaskId);
            if (task == null) throw new KeyNotFoundException("A feladat nem található.");

            if (task.UserId != command.UserId)
                throw new UnauthorizedAccessException("Nincs jogosultsága ezt a feladatot megnézni!");

            var recommendation = await _recommendationRepository.GetByTaskIdAsync(command.TaskId);
            if (recommendation == null) throw new InvalidOperationException("Nincs elérhető AI ajánlás ehhez a feladathoz.");

            task.AddSubTask("Az Ai által javasolt ellenörzés Végrehajtása", false);
            task.AddSubTask($"Kockázati szint kezelése: {recommendation.RiskLevel}", false);

            task.MarkAsInProgress();

            await _taskRepository.UpdateAsync(task);
        }
    }
}
