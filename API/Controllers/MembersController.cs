using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController(AppDbContext dbContext) : ControllerBase
    {
        [HttpGet("GetAllMembers")]
        public async Task<ActionResult<IReadOnlyList<AppUser>>> GetAllMembers()
        {
            var members = await dbContext.Users.ToListAsync();

            return members;
        }

        [HttpGet("{Id}")]
        public async Task<ActionResult<AppUser>> GetMemberById(string id)
        {
            var member = await dbContext.Users.FindAsync(id);

            if (member == null) return NotFound();

            return member;
        }
    }

}
