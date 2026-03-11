using System;
using ProjectHealthMonitor.DTOs;
using ProjectHealthMonitor.Models;
using ProjectHealthMonitor.Repositories;

namespace ProjectHealthMonitor.Services
{
    public class ProjectHealthService : IProjectHealthService
    {
        private readonly IProjectRepository _projectRepository;

        public ProjectHealthService(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        public ProjectHealthResponse EvaluateProjectHealth(ProjectProgressRequest request)
        {
            decimal completionPercentage = request.TotalFloorsPlanned == 0 
                ? 0 
                : ((decimal)request.FloorsCompleted / request.TotalFloorsPlanned) * 100M;
                
            decimal budgetUtilizationPercentage = request.TotalBudget == 0 
                ? 0 
                : (request.AmountSpent / request.TotalBudget) * 100M;

            string healthStatus = DetermineHealthStatus(completionPercentage, budgetUtilizationPercentage);

            var response = new ProjectHealthResponse
            {
                CompletionPercentage = Math.Round(completionPercentage, 2),
                BudgetUtilizationPercentage = Math.Round(budgetUtilizationPercentage, 2),
                ProjectHealthStatus = healthStatus,
                EvaluationDate = DateTime.UtcNow
            };

            var record = new ProjectEvaluationRecord
            {
                ProjectName = request.ProjectName,
                SiteEngineerName = request.SiteEngineerName,
                CompletionPercentage = response.CompletionPercentage,
                BudgetUtilizationPercentage = response.BudgetUtilizationPercentage,
                ProjectHealthStatus = response.ProjectHealthStatus,
                EvaluationDate = response.EvaluationDate
            };
            
            _projectRepository.Add(record);

            return response;
        }

        private string DetermineHealthStatus(decimal completionPercentage, decimal budgetUtilizationPercentage)
        {
            if (completionPercentage < 30M && budgetUtilizationPercentage > 50M)
            {
                return "Critical Delay";
            }
            if (budgetUtilizationPercentage > completionPercentage + 15M)
            {
                return "Over Budget Risk";
            }
            if (completionPercentage >= budgetUtilizationPercentage)
            {
                return "On Track";
            }

            return "Needs Monitoring";
        }
    }
}
