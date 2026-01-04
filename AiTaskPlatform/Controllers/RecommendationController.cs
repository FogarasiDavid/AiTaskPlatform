using AiTaskPlatform.Application.Commands;
using AiTaskPlatform.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AiTaskPlatform.Api.Controllers
{
    [Authorize]
    [Route("api/tasks/{taskId}/recommendation")] 
    [ApiController]
    public class RecommendationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RecommendationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetRecommendation(Guid taskId)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var query = new GetRecommendationQuery(taskId, userId);

            var recommendation = await _mediator.Send(query);

            if (recommendation == null) return NotFound("Még nincs AI elemzés ehhez a feladathoz.");
            return Ok(recommendation);
        }

        [HttpPost("apply")]
        public async Task<IActionResult> ApplyRecommendation(Guid taskId)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var command = new ApplyRecommendationCommand(taskId, userId);

            await _mediator.Send(command);
            return Ok("Az AI javaslatai alapján a feladat frissült.");
        }
    }
}