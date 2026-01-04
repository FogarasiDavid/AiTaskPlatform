using AiTaskPlatform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiTaskPlatform.Domain.Entities
{
    public class Recommendation
    {
        public Guid Id { get;private set; }
        public Guid TaskId { get;private set; }
        public int PriorityScore { get;private set; }
        public RiskLevel RiskLevel { get;private set; }
        public DateTime CreatedAt { get;private set;}

        private Recommendation() { }

        public Recommendation (Guid taskId, int priorityscore,  RiskLevel ricklevel)
        {
            if (taskId == Guid.Empty) throw new ArgumentException("Valamelyik taskhoz kell tartoznia");
            if(priorityscore < 1 ||  priorityscore >= 100) throw new ArgumentOutOfRangeException(nameof(priorityscore),"A PriorityScorenak 1 és 100 között kell lennie");

            Id = Guid.NewGuid();
            TaskId = taskId;
            PriorityScore = priorityscore;
            RiskLevel = ricklevel;
            CreatedAt = DateTime.UtcNow;
        }



    }
}
