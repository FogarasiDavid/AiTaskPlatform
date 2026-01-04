using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiTaskPlatform.Domain.Events
{
    public record TaskDeadlineRiskDetectedEvent(
        Guid TaskId,
        int DaysLeft
    ) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
