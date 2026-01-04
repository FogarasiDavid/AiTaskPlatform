using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace AiTaskPlatform.Application.Commands
{
    public record CreateTaskCommand(Guid UserId, string Title, string Description, DateTime DeadLine) : IRequest<Guid>;
}
