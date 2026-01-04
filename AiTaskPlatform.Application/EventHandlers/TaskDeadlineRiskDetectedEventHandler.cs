using MediatR;
using AiTaskPlatform.Domain.Events;
using AiTaskPlatform.Application.Interfaces;
using DomainEntity = AiTaskPlatform.Domain.Entities;
using AiTaskPlatform.Domain.Enums;

namespace AiTaskPlatform.Application.EventHandlers
{
    public class TaskDeadlineRiskDetectedEventHandler : INotificationHandler<TaskDeadlineRiskDetectedEvent>
    {
        private readonly INotificationRepository _notificationRepo;
        private readonly ITaskRepository _taskRepo;

        public TaskDeadlineRiskDetectedEventHandler(INotificationRepository notificationRepo, ITaskRepository taskRepo)
        {
            _notificationRepo = notificationRepo;
            _taskRepo = taskRepo;
        }

        public async Task Handle(TaskDeadlineRiskDetectedEvent notification, CancellationToken cancellationToken)
        {
            var task = await _taskRepo.GetByIdAsync(notification.TaskId);
            if (task == null) return;

            var message = $"Figyelem! A feladat határideje közeleg! Már csak {notification.DaysLeft} nap maradt.";

            var notif = new DomainEntity.Notification(
                task.UserId,
                NotificationType.System,
                message
            );

            await _notificationRepo.AddAsync(notif);
        }
    }
}