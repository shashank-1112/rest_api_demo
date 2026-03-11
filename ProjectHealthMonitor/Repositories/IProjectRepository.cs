using System.Collections.Generic;
using ProjectHealthMonitor.Models;

namespace ProjectHealthMonitor.Repositories
{
    public interface IProjectRepository
    {
        void Add(ProjectEvaluationRecord record);
        IEnumerable<ProjectEvaluationRecord> GetAll();
    }
}
