using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainEntity = AiTaskPlatform.Domain.Entities.Task;


namespace AiTaskPlatform.Application.Queries
{
    public record GetTaskDetailsQuery(Guid TaskId, Guid UserId) : IRequest<DomainEntity?>;
}
