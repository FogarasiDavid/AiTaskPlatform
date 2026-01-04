using AiTaskPlatform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiTaskPlatform.Domain.Events
{
    public record RecommendationGeneratedEvent(
    Guid TaskId,
    int PriorityScore,
    RiskLevel RiskLevel 
) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
