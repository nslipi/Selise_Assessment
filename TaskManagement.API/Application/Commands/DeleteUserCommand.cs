namespace TaskManagement.API.Application.Commands
{
    using MediatR;
    public record DeleteUserCommand(int Id) : IRequest;
}
