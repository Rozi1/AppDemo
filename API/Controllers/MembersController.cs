using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController(AppDbContext context) : ControllerBase
    {
        // GET: api/members
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<AppUser>>> GetMembers()
        {
            // Placeholder for getting all members
            var members = await context.Users.ToListAsync();
            return members;
        }

        // GET: api/members/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<AppUser>> GetMember(int id)
        {
            var member = await context.Users.FindAsync(id);
            // Placeholder for getting a single member by id
            if (member == null)
            {
                return NotFound();
            }
            return member;
        }
    }
}