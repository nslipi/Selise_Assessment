namespace TaskManagement.API.Application.Handlers
{
    using MediatR;
    using Microsoft.EntityFrameworkCore;
    using TaskManagement.API.Application.Commands;
    using TaskManagement.API.Application.Queries;
    using TaskManagement.API.Domain.Entities;
    using TaskManagement.API.Infrastructure.Data;

    public class TeamHandler :
        IRequestHandler<CreateTeamCommand, int>,
        IRequestHandler<UpdateTeamCommand>,
        IRequestHandler<DeleteTeamCommand>,
        IRequestHandler<GetTeamsQuery, List<Team>>
    {
        private readonly AppDbContext _context;

        public TeamHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateTeamCommand request, CancellationToken ct)
        {
            var team = new Team
            {
                Name = request.Name,
                Description = request.Description
            };

            _context.Teams.Add(team);
            await _context.SaveChangesAsync(ct);
            return team.Id;
        }

        public async Task Handle(UpdateTeamCommand request, CancellationToken ct)
        {
            var team = await _context.Teams.FindAsync(request.Id);
            if (team == null) return;

            team.Name = request.Name;
            team.Description = request.Description;
            await _context.SaveChangesAsync(ct);
        }

        public async Task Handle(DeleteTeamCommand request, CancellationToken ct)
        {
            var team = await _context.Teams.FindAsync(request.Id);
            if (team == null) return;

            _context.Teams.Remove(team);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<List<Team>> Handle(GetTeamsQuery request, CancellationToken ct)
        {
            return await _context.Teams.ToListAsync(ct);
        }
    }

}
