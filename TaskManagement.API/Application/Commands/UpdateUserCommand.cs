namespace TaskManagement.API.Application.Commands
{
    using MediatR;
    using TaskManagement.API.Domain.Enums;

    public record UpdateUserCommand(int Id, string FullName, string Email, UserRole Role) : IRequest;
}
