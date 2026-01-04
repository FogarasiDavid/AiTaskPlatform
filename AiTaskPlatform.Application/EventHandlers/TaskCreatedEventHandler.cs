using AiTaskPlatform.Application.Interfaces; 
using AiTaskPlatform.Domain.Events;
using MediatR;

namespace AiTaskPlatform.Application.EventHandlers
{
    public class TaskCreatedEventHandler : INotificationHandler<TaskCreatedEvent>
    {
        private readonly IBackgroundTaskQueue _queue;

        public TaskCreatedEventHandler(IBackgroundTaskQueue queue)
        {
            _queue = queue;
        }

        public async Task Handle(TaskCreatedEvent notification, CancellationToken cancellationToken)
        {
            await _queue.QueueBackgroundWorkItemAsync(notification.TaskId, cancellationToken);
        }
    }
}