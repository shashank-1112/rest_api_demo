using ProjectHealthMonitor.DTOs;

namespace ProjectHealthMonitor.Services
{
    public interface IProjectHealthService
    {
        ProjectHealthResponse EvaluateProjectHealth(ProjectProgressRequest request);
    }
}
