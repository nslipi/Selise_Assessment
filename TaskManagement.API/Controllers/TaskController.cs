
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.API.Application.Commands;
using TaskManagement.API.Application.Queries;

namespace TaskManagement.API.Controllers
{   

    [ApiController]
    [Route("api/tasks")]
    public class TasksController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TasksController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ALL ROLES
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
            => Ok(await _mediator.Send(new GetAllTasksQuery()));

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
        {
            var task = await _mediator.Send(new GetTaskByIdQuery(id));
            if (task == null) return NotFound();
            return Ok(task);
        }

        // MANAGER = CREATE
        [HttpPost]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Create(CreateTaskCommand command)
            => Ok(await _mediator.Send(command));

        // MANAGER = UPDATE TASK INFO
        [HttpPut]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Update(UpdateTaskCommand command)
        {
            await _mediator.Send(command);
            return NoContent();
        }

        // EMPLOYEE = UPDATE STATUS ONLY
        [HttpPut("status")]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> UpdateStatus(UpdateTaskStatusCommand command)
        {
            await _mediator.Send(command);
            return NoContent();
        }
    }

}
