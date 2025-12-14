namespace TaskManagement.API.Application.Commands
{
    using MediatR;
    using TaskManagement.API.Domain.Enums;

    public record UpdateTaskStatusCommand(
        int TaskId,
        TaskCurrentStatus Status
    ) : IRequest;

}
