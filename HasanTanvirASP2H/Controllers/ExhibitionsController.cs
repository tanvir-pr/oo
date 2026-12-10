using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HasanTanvirASP2H.Data;
using HasanTanvirASP2H.DTOs;

namespace HasanTanvirASP2H.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExhibitionsController : ControllerBase
{
    private readonly ExhibitionDbContext _context;

    public ExhibitionsController(ExhibitionDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [Produces("application/json")]
    [ProducesResponseType(typeof(IEnumerable<ExhibitionResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ExhibitionResponse>>> GetAll()
    {
        var exhibitions = await _context.Exhibitions
            .Include(e => e.Museum)
            .Select(e => new ExhibitionResponse
            {
                Id = e.Id,
                Title = e.Title,
                TicketPrice = e.TicketPrice,
                DailyCapacity = e.DailyCapacity,
                DurationMinutes = e.DurationMinutes,
                Description = e.Description,
                IsOpen = e.IsOpen,
                MuseumName = e.Museum!.Name
            })
            .ToListAsync();

        return Ok(exhibitions);
    }

    [HttpGet("{id}")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ExhibitionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExhibitionResponse>> GetById(int id)
    {
        var exhibition = await _context.Exhibitions
            .Include(e => e.Museum)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (exhibition == null)
            return NotFound();

        return Ok(new ExhibitionResponse
        {
            Id = exhibition.Id,
            Title = exhibition.Title,
            TicketPrice = exhibition.TicketPrice,
            DailyCapacity = exhibition.DailyCapacity,
            DurationMinutes = exhibition.DurationMinutes,
            Description = exhibition.Description,
            IsOpen = exhibition.IsOpen,
            MuseumName = exhibition.Museum!.Name
        });
    }
}
