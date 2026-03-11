using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectHealthMonitor.DTOs;
using ProjectHealthMonitor.Services;
using ProjectHealthMonitor.Repositories;

namespace ProjectHealthMonitor.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectHealthService _healthService;
        private readonly IProjectRepository _projectRepository;
        private readonly ILogger<ProjectController> _logger;

        public ProjectController(
            IProjectHealthService healthService, 
            IProjectRepository projectRepository,
            ILogger<ProjectController> logger)
        {
            _healthService = healthService;
            _projectRepository = projectRepository;
            _logger = logger;
        }

        [HttpPost("progress")]
        public IActionResult EvaluateProgress([FromBody] ProjectProgressRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Receiving progress evaluation request for project {ProjectName}", request.ProjectName);
            
            var response = _healthService.EvaluateProjectHealth(request);
            
            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetAllEvaluations()
        {
            _logger.LogInformation("Retrieving all project evaluations.");
            var records = _projectRepository.GetAll();
            return Ok(records);
        }
    }
}
