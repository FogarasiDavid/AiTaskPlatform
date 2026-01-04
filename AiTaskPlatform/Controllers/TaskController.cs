using AiTaskPlatform.Application.Commands;
using AiTaskPlatform.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AiTaskPlatform.Api.Controllers
{
    [Authorize] 
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TaskController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequest request)
        {
            var userId = GetUserId();
            var command = new CreateTaskCommand(userId, request.Title, request.Description, request.Deadline);

            var taskId = await _mediator.Send(command);

            return CreatedAtAction(nameof(GetTask), new { id = taskId }, new { id = taskId });
        }

        [HttpGet]
        public async Task<IActionResult> GetTasks()
        {
            var userId = GetUserId();
            var query = new GetTasksQuery(userId);

            var tasks = await _mediator.Send(query);
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTask(Guid id)
        {
            var userId = GetUserId();
            var query = new GetTaskDetailsQuery(id, userId);

            var task = await _mediator.Send(query);

            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpPut("{id}/complete")]
        public async Task<IActionResult> CompleteTask(Guid id)
        {
            var userId = GetUserId();
            var command = new CompleteTaskCommand(id, userId);

            await _mediator.Send(command);
            return NoContent();
        }

        private Guid GetUserId()
        {
            var idString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.Parse(idString!);
        }

        public record CreateTaskRequest(string Title, string Description, DateTime Deadline);
    }
}