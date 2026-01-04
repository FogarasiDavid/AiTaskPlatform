using AiTaskPlatform.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainEntity = AiTaskPlatform.Domain.Entities.Task;

namespace AiTaskPlatform.Application.Commands
{
    public class CompleteTaskCommandHandler : IRequestHandler<CompleteTaskCommand>
    {
        private readonly ITaskRepository _taskRepository;

        public CompleteTaskCommandHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task Handle(CompleteTaskCommand command, CancellationToken ct)
        {
            var task = await _taskRepository.GetByIdAsync(command.TaskId);
            if (task == null) throw new KeyNotFoundException("A feladat nem található.");

            if (task.UserId != command.UserId) 
                throw new UnauthorizedAccessException("Nincs jogosultsága ezt a feladatot megnézni!");

            task.MarkAsCompleted();
            await _taskRepository.UpdateAsync(task);
     
        }

    }
}
