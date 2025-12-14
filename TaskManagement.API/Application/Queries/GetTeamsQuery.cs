namespace TaskManagement.API.Application.Queries
{
    using MediatR;
    using TaskManagement.API.Domain.Entities;

    public record GetTeamsQuery() : IRequest<List<Team>>;

}
