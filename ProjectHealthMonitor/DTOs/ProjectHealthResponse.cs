using System;

namespace ProjectHealthMonitor.DTOs
{
    public class ProjectHealthResponse
    {
        public decimal CompletionPercentage { get; set; }
        public decimal BudgetUtilizationPercentage { get; set; }
        public string? ProjectHealthStatus { get; set; }
        public DateTime EvaluationDate { get; set; }
    }
}
