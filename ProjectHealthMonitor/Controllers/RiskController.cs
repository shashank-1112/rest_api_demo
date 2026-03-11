// using System.Threading.Tasks;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Logging;
// using ProjectHealthMonitor.DTOs;
// using ProjectHealthMonitor.Services;

// namespace ProjectHealthMonitor.Controllers
// {
//     [ApiController]
//     [Route("[controller]")]
//     public class RiskController : ControllerBase
//     {
//         private readonly IRiskEvaluationService _riskService;
//         private readonly ILogger<RiskController> _logger;

//         public RiskController(IRiskEvaluationService riskService, ILogger<RiskController> logger)
//         {
//             _riskService = riskService;
//             _logger = logger;
//         }

//         [HttpPost("evaluate")]
//         public async Task<IActionResult> EvaluateRisk([FromBody] ProjectProgressRequest request)
//         {
//             if (!ModelState.IsValid)
//             {
//                 return BadRequest(ModelState);
//             }

//             _logger.LogInformation("Receiving risk evaluation request for project {ProjectName}", request.ProjectName);
            
//             var response = await _riskService.EvaluateRiskAsync(request);
            
//             return Ok(response);
//         }
//     }
// }
