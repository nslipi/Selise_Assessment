
using MediatR;
namespace TaskManagement.API.Application.Commands
{
    public record CreateTaskCommand(
        string Title,
        string Description,
        int AssignedToUserId,
        int CreatedByUserId,
        int TeamId,
        DateTime DueDate
    ) : IRequest<int>;


}
