using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("users_yarn")]
public class UsersYarnController : ControllerBase
{
    private readonly ILogger<UsersYarnController> _logger;
    private PgContext _db;

    public UsersYarnController(ILogger<UsersYarnController> logger, PgContext db)
    {
        _logger = logger;
        _db = db;
    }

    [HttpPost()]
    public async Task<ActionResult<UsersYarnReadDto>> AddUserYarn(UsersYarnCreateDto usersYarnCreateDto)
    {   
        UsersYarn usersYarn = new UsersYarn
        {
            Id = Guid.NewGuid(),
            Color = usersYarnCreateDto.Color,
            UserId = usersYarnCreateDto.UserId,
            NumSkein = usersYarnCreateDto.NumSkein,
            YarnId = usersYarnCreateDto.YarnId
        };

        await _db.UsersYarns.AddAsync(usersYarn);
        await _db.SaveChangesAsync();

        var usersYarnReadDto = new UsersYarnReadDto
        {
            Id = usersYarn.Id,
            Color = usersYarn.Color,
            NumSkein = usersYarn.NumSkein,
            UserId = usersYarn.UserId,
            YarnId = usersYarn.YarnId
        };

        return usersYarnReadDto;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UsersYarnReadDto>> GetUsersYarnById(Guid id)
    {
        UsersYarn? usersYarn = await _db.UsersYarns.Where(u => u.Id == id).FirstOrDefaultAsync();
        if (usersYarn == null)
        {
            return NotFound();
        }

        var usersYarnReadDto = new UsersYarnReadDto
        {
            Id = usersYarn.Id,
            Color = usersYarn.Color,
            NumSkein = usersYarn.NumSkein,
            UserId = usersYarn.UserId,
            YarnId = usersYarn.YarnId
        };

        return usersYarnReadDto;
    }

    [HttpGet()]
    public async Task<ActionResult<List<UsersYarnReadDto>>> GetUsersYarnsByUser([FromQuery] Guid user_id)
    {
        List<UsersYarnReadDto> usersYarns = await _db.UsersYarns
            .Select(u => new UsersYarnReadDto
            {
                Id = u.Id,
                Color = u.Color,
                NumSkein = u.NumSkein,
                UserId = u.UserId,
                YarnId = u.YarnId
            })
            .ToListAsync();

        return usersYarns;
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<UsersYarnReadDto>> UpdateUsersYarns(Guid id, UsersYarnUpdateDto usersYarnUpdateDto)
    {
        UsersYarn? usersYarn = await _db.UsersYarns.Where(u => u.Id == id).FirstOrDefaultAsync();
        if (usersYarn == null)
        {
            return NotFound();
        }

        // update the usersyarn
        usersYarn.UserId = usersYarnUpdateDto.UserId;
        usersYarn.YarnId = usersYarnUpdateDto.YarnId;
        usersYarn.Color = usersYarnUpdateDto.Color;
        usersYarn.NumSkein = usersYarnUpdateDto.NumSkein;
        
        await _db.SaveChangesAsync();

        var usersYarnReadDto = new UsersYarnReadDto
        {
            Id = usersYarn.Id,
            Color = usersYarn.Color,
            NumSkein = usersYarn.NumSkein,
            UserId = usersYarn.UserId,
            YarnId = usersYarn.YarnId
        };

        return usersYarnReadDto;
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUsersYarn(Guid id)
    {
        UsersYarn? usersYarn = await _db.UsersYarns.FindAsync(id);
        if (usersYarn != null)
        {
            _db.UsersYarns.Remove(usersYarn);
            await _db.SaveChangesAsync();
        }

        return Ok();
    }
}
