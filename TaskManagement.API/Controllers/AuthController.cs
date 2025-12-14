
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagement.API.Application.Auth;
using TaskManagement.API.Domain.Entities;
using TaskManagement.API.Helpers;
using TaskManagement.API.Infrastructure.Data;

namespace TaskManagement.API.Controllers
{
  
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtTokenGenerator _jwtGenerator;

        public AuthController(AppDbContext context, JwtTokenGenerator jwtGenerator)
        {
            _context = context;
            _jwtGenerator = jwtGenerator;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null)
                return Unauthorized("Invalid email or password");

            if (user.Password != request.Password)
                return Unauthorized("Invalid email or password");

            var token = _jwtGenerator.GenerateToken(user);

            return Ok(new { Token = token });
        }
    }

}
