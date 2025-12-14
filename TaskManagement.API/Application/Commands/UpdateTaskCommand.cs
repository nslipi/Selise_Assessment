namespace TaskManagement.API.Application.Commands
{
    using MediatR;

    public record UpdateTaskCommand(
        int Id,
        string Title,
        string Description,
        DateTime DueDate
    ) : IRequest;

}
