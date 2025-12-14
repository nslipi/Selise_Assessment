using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagement.API.Application.Commands;
using TaskManagement.API.Application.Queries;
using TaskManagement.API.Domain.Entities;
using TaskManagement.API.Infrastructure.Data;

namespace TaskManagement.API.Application.Handlers
{
   
    public class UserHandlers :
    IRequestHandler<CreateUserCommand, int>,
    IRequestHandler<UpdateUserCommand>,
    IRequestHandler<DeleteUserCommand>,
    IRequestHandler<GetUsersQuery, List<User>>
    {
        private readonly AppDbContext _context;

        public UserHandlers(AppDbContext context)
        {
            _context = context;
        }


        public async Task<int> Handle(CreateUserCommand request, CancellationToken ct)
        {

            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                Role = request.Role,
                Password = request.Password
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync(ct);
            return user.Id;
        }


        public async Task Handle(UpdateUserCommand request, CancellationToken ct)
        {
            var user = await _context.Users.FindAsync(request.Id);
            if (user == null) return;
            user.FullName = request.FullName;
            user.Email = request.Email;
            user.Role = request.Role;
            await _context.SaveChangesAsync(ct);
        }


        public async Task Handle(DeleteUserCommand request, CancellationToken ct)
        {
            var user = await _context.Users.FindAsync(request.Id);
            if (user == null) return;
            _context.Users.Remove(user);
            await _context.SaveChangesAsync(ct);
        }


        public async Task<List<User>> Handle(GetUsersQuery request, CancellationToken ct)
        {
            return await _context.Users.ToListAsync(ct);
        }
    }
}
