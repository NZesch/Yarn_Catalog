using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("user")]
public class UserController : ControllerBase
{
    private readonly ILogger<UserController> _logger;
    private PgContext _db;

    public UserController(ILogger<UserController> logger, PgContext db)
    {
        _logger = logger;
        _db = db;
    }

    [HttpPost()]
    public async Task<ActionResult<UserReadDto>> AddUser(UserCreateDto userCreateDto)
    {   
        User user = new User
        {
            Id = Guid.NewGuid(),
            Name = userCreateDto.Name
        };

        await _db.Users.AddAsync(user);
        await _db.SaveChangesAsync();

        var userReadDto = new UserReadDto
        {
            Id = user.Id,
            Name = user.Name,
            UsersYarns = user.UsersYarns
        };

        return userReadDto;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserReadDto>> GetUserById(Guid id)
    {
        User? user = await _db.Users.Where(u => u.Id == id).FirstOrDefaultAsync();
        if (user == null)
        {
            return NotFound();
        }

        var userReadDato = new UserReadDto
        {
            Id = user.Id,
            Name = user.Name,
            UsersYarns = user.UsersYarns
        };

        return userReadDato;
    }

    [HttpGet()]
    public async Task<ActionResult<List<UserReadDto>>> GetUsers()
    {
        List<UserReadDto> users = await _db.Users
            .Select(u => new UserReadDto
            {
                Id = u.Id,
                Name = u.Name,
                UsersYarns = u.UsersYarns
            })
            .ToListAsync();

        return users;
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<UserReadDto>> UpdateUsers(Guid id, UserUpdateDto userUpdateDto)
    {
        User? user = await _db.Users.Where(u => u.Id == id).FirstOrDefaultAsync();
        if (user == null)
        {
            return NotFound();
        }

        // update the user
        user.Name = userUpdateDto.Name;
        await _db.SaveChangesAsync();

        var userReadDto = new UserReadDto
        {
            Id = user.Id,
            Name = user.Name,
            UsersYarns = user.UsersYarns
        };

        return userReadDto;
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUser(Guid id)
    {
        User? user = await _db.Users.FindAsync(id);
        if (user != null)
        {
            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
        }

        return Ok();
    }
}
