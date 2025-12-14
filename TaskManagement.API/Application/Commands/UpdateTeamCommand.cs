namespace TaskManagement.API.Application.Commands
{
    using MediatR;

    public record UpdateTeamCommand(int Id, string Name, string Description) : IRequest;

}
