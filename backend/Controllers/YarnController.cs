using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("yarn")]
public class YarnController : ControllerBase
{
    private readonly ILogger<YarnController> _logger;
    private PgContext _db;

    public YarnController(ILogger<YarnController> logger, PgContext db)
    {
        _logger = logger;
        _db = db;
    }

    [HttpPost()]
    public async Task<ActionResult<YarnReadDto>> AddYarn(YarnCreateDto yarnCreateDto)
    {
        Yarn? existing_yarn = await _db.Yarns.Where(y => y.Color == yarnCreateDto.Color).FirstOrDefaultAsync();
        if (existing_yarn != null)
        {
            return Conflict();
        }
        
        Yarn yarn = new Yarn
        {
            Id = Guid.NewGuid(),
            Color = yarnCreateDto.Color,
            Yards = yarnCreateDto.Yards,
            Brand = yarnCreateDto.Brand,
            Weight = yarnCreateDto.Weight,
            YarnType = yarnCreateDto.YarnType
        };

        await _db.Yarns.AddAsync(yarn);
        await _db.SaveChangesAsync();

        var yarnReadDto = new YarnReadDto
        {
            Id = yarn.Id,
            Color = yarn.Color,
            Yards = yarn.Yards,
            Brand = yarn.Brand,
            Weight = yarn.Weight,
            YarnType = yarn.YarnType
        };

        return yarnReadDto;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<YarnReadDto>> GetYarnById(Guid id)
    {
        Yarn? yarn = await _db.Yarns.Where(y => y.Id == id).FirstOrDefaultAsync();
        if (yarn == null)
        {
            return NotFound();
        }

        var yarnReadDto = new YarnReadDto
        {
            Id = yarn.Id,
            Color = yarn.Color,
            Yards = yarn.Yards,
            Brand = yarn.Brand,
            Weight = yarn.Weight,
            YarnType = yarn.YarnType
        };

        return yarnReadDto;
    }

    [HttpGet()]
    public async Task<ActionResult<List<YarnReadDto>>> GetYarns()
    {
        List<YarnReadDto> yarns = await _db.Yarns
            .Select(y => new YarnReadDto
            {
                Id = y.Id,
                Color = y.Color,
                Yards = y.Yards,
                Brand = y.Brand,
                Weight = y.Weight,
                YarnType = y.YarnType
            })
            .ToListAsync();

        return yarns;
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<YarnReadDto>> UpdateYarn(Guid id, YarnUpdateDto yarnUpdateDto)
    {
        Yarn? yarn = await _db.Yarns.Where(y => y.Id == id).FirstOrDefaultAsync();
        if (yarn == null)
        {
            return NotFound();
        }

        // update the user
        yarn.Color = yarnUpdateDto.Color;
        yarn.Color = yarnUpdateDto.Color;
        yarn.Yards = yarnUpdateDto.Yards;
        yarn.Brand = yarnUpdateDto.Brand;
        yarn.Weight = yarnUpdateDto.Weight;
        yarn.YarnType = yarnUpdateDto.YarnType;

        await _db.SaveChangesAsync();

        var yarnReadDto = new YarnReadDto
        {
            Id = yarn.Id,
            Color = yarn.Color,
            Yards = yarn.Yards,
            Brand = yarn.Brand,
            Weight = yarn.Weight,
            YarnType = yarn.YarnType
        };

        return yarnReadDto;
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUser(Guid id)
    {
        Yarn? yarn = await _db.Yarns.FindAsync(id);
        if (yarn != null)
        {
            _db.Yarns.Remove(yarn);
            await _db.SaveChangesAsync();
        }

        return Ok();
    }
}
