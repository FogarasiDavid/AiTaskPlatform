using AiTaskPlatform.Application.Interfaces;
using AiTaskPlatform.Domain.Events;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using DomainEntity = AiTaskPlatform.Domain.Entities.Task;

namespace AiTaskPlatform.Application.Commands
{
    public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, Guid>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IMediator _mediator;

        public CreateTaskCommandHandler(ITaskRepository taskRepository, IMediator mediator)
        {
            _taskRepository = taskRepository;
            _mediator = mediator;
        }

        public async Task<Guid> Handle(CreateTaskCommand command,CancellationToken ct)
        {
            var task = new DomainEntity(
                command.UserId,
                command.Title,
                command.Description,
                command.DeadLine
                );
            await _taskRepository.AddAsync(task);
            await _mediator.Publish(new TaskCreatedEvent(task.Id, task.UserId, task.Title), ct);
            return task.Id;
        }
    }
}
