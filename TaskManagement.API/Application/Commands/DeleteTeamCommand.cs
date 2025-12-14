namespace TaskManagement.API.Application.Commands
{
    using MediatR;

    public record DeleteTeamCommand(int Id) : IRequest;

}
