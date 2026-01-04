using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AiTaskPlatform.Domain.Entities;
using AiTaskPlatform.Domain.Enums;
using DomainEntity = AiTaskPlatform.Domain.Entities.Task;

namespace AiTaskPlatform.Application.Interfaces
{
    public record AiAnalysisResult(
        int PriorityScore,
        RiskLevel RiskLevel
    );

    public interface IAiTaskAnalyzer
    {
        Task<AiAnalysisResult> AnalyzeAsync(DomainEntity task, CancellationToken stoppingToken);
    }
}