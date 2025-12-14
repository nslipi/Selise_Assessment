namespace TaskManagement.API.Application.Commands
{
    using MediatR;

    public record CreateTeamCommand(string Name, string Description) : IRequest<int>;

}
