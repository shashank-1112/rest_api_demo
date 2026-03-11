using System.Threading.Tasks;
using ProjectHealthMonitor.DTOs;

namespace ProjectHealthMonitor.Services
{
    public interface IRiskEvaluationService
    {
        Task<ProjectHealthResponse> EvaluateRiskAsync(ProjectProgressRequest request);
    }
}
