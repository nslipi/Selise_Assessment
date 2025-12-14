using Microsoft.AspNetCore.Mvc;

namespace TaskManagement.API.Controllers
{
    using MediatR;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using TaskManagement.API.Application.Commands;
    using TaskManagement.API.Application.Queries;

    [ApiController]
    [Route("api/teams")]
    [Authorize(Roles = "Admin")]
    public class TeamsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TeamsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
            => Ok(await _mediator.Send(new GetTeamsQuery()));

        [HttpPost]
        public async Task<IActionResult> Create(CreateTeamCommand cmd)
            => Ok(await _mediator.Send(cmd));

        [HttpPut]
        public async Task<IActionResult> Update(UpdateTeamCommand cmd)
        {
            await _mediator.Send(cmd);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteTeamCommand(id));
            return NoContent();
        }
    }

}
