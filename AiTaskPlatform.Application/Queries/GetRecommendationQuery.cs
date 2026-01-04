using AiTaskPlatform.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiTaskPlatform.Application.Queries
{
    public record GetRecommendationQuery(Guid TaskId, Guid UserId) : IRequest<Recommendation?>;
}
