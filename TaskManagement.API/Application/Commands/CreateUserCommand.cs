namespace TaskManagement.API.Application.Commands
{
    using MediatR;
    using TaskManagement.API.Domain.Enums;

    public record CreateUserCommand(string FullName, string Email, UserRole Role, string Password) : IRequest<int>;
}
