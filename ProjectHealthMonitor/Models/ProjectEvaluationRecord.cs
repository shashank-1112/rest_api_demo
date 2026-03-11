using System;

namespace ProjectHealthMonitor.Models
{
    public class ProjectEvaluationRecord
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string? ProjectName { get; set; }
        public string? SiteEngineerName { get; set; }
        public decimal CompletionPercentage { get; set; }
        public decimal BudgetUtilizationPercentage { get; set; }
        public string? ProjectHealthStatus { get; set; }
        public DateTime EvaluationDate { get; set; }
    }
}
