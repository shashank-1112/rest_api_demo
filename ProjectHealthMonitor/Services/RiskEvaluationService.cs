using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ProjectHealthMonitor.DTOs;

namespace ProjectHealthMonitor.Services
{
    public class RiskEvaluationService : IRiskEvaluationService
    {
        private readonly IProjectHealthService _healthService;
        private readonly ILogger<RiskEvaluationService> _logger;

        public RiskEvaluationService(IProjectHealthService healthService, ILogger<RiskEvaluationService> logger)
        {
            _healthService = healthService;
            _logger = logger;
        }

        public async Task<ProjectHealthResponse> EvaluateRiskAsync(ProjectProgressRequest request)
        {
            _logger.LogInformation("Attempting to evaluate risk for project {ProjectName}", request.ProjectName);
            
            await Task.Delay(500);

            var response = _healthService.EvaluateProjectHealth(request);

            _logger.LogInformation("Risk evaluated. Status: {Status}", response.ProjectHealthStatus);
            
            return response;
        }
    }
}
