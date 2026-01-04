using MediatR;
using AiTaskPlatform.Domain.Events;
using AiTaskPlatform.Application.Interfaces;
using DomainEntity = AiTaskPlatform.Domain.Entities;
using AiTaskPlatform.Domain.Enums;

namespace AiTaskPlatform.Application.EventHandlers
{
    public class RecommendationGeneratedEventHandler : INotificationHandler<RecommendationGeneratedEvent>
    {
        private readonly INotificationRepository _notificationRepo;
        private readonly ITaskRepository _taskRepo;

        public RecommendationGeneratedEventHandler(INotificationRepository notificationRepo, ITaskRepository taskRepo)
        {
            _notificationRepo = notificationRepo;
            _taskRepo = taskRepo;
        }

        public async Task Handle(RecommendationGeneratedEvent notification, CancellationToken cancellationToken)
        {
            var task = await _taskRepo.GetByIdAsync(notification.TaskId);
            if (task == null) return;

            var message = $"AI ajánlás elérhető! Kockázat: {notification.RiskLevel}, Prioritás: {notification.PriorityScore}";

            var notif = new DomainEntity.Notification(
                task.UserId,
                NotificationType.System,
                message
            );

            await _notificationRepo.AddAsync(notif);
        }

    }
}