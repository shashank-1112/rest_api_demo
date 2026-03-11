using System.Collections.Concurrent;
using System.Collections.Generic;
using ProjectHealthMonitor.Models;

namespace ProjectHealthMonitor.Repositories
{
    public class InMemoryProjectRepository : IProjectRepository
    {
        private readonly ConcurrentBag<ProjectEvaluationRecord> _records = new ConcurrentBag<ProjectEvaluationRecord>();

        public void Add(ProjectEvaluationRecord record)
        {
            _records.Add(record);
        }

        public IEnumerable<ProjectEvaluationRecord> GetAll()
        {
            return _records;
        }
    }
}
