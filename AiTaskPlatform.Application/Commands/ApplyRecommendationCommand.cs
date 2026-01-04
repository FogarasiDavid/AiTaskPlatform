using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiTaskPlatform.Application.Commands
{
    public record ApplyRecommendationCommand(Guid TaskId, Guid UserId) : IRequest;
}
