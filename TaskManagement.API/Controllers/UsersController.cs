using Microsoft.AspNetCore.Mvc;

namespace TaskManagement.API.Controllers
{
    using MediatR;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using TaskManagement.API.Application.Commands;
    using TaskManagement.API.Application.Queries;

    [ApiController]
    [Route("api/users")]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UsersController(IMediator mediator) => _mediator = mediator;


        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _mediator.Send(new GetUsersQuery()));


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserCommand cmd)
        {
            var userId = await _mediator.Send(cmd);
            return Ok(userId);
        }


        [HttpPut]
        public async Task<IActionResult> Update(UpdateUserCommand cmd)
        {
            await _mediator.Send(cmd);
            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteUserCommand(id));
            return NoContent();
        }
    }
}
