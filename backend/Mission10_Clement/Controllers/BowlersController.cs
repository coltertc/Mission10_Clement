using Mission10_Clement.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mission10_Clement.Controllers;

/// <summary>API controller for bowlers. Returns only Marlins and Sharks.</summary>
[Route("api/[controller]")]
[ApiController]
public class BowlersController : ControllerBase
{
    private readonly BowlingLeagueContext _context;

    public BowlersController(BowlingLeagueContext context)
    {
        _context = context;
    }

    /// <summary>GET all bowlers on the Marlins or Sharks teams.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BowlerDto>>> GetBowlers()
    {
        var allowedTeams = new[] { "Marlins", "Sharks" };

        var bowlers = await _context.Bowlers
            .Include(b => b.Team)
            .Where(b => b.Team != null && allowedTeams.Contains(b.Team.TeamName))
            .Select(b => new BowlerDto
            {
                BowlerId = b.BowlerId,
                FirstName = b.BowlerFirstName,
                MiddleInit = b.BowlerMiddleInit,
                LastName = b.BowlerLastName,
                TeamName = b.Team!.TeamName,
                Address = b.BowlerAddress,
                City = b.BowlerCity,
                State = b.BowlerState,
                Zip = b.BowlerZip,
                PhoneNumber = b.BowlerPhoneNumber
            })
            .ToListAsync();

        return Ok(bowlers);
    }
}

/// <summary>Data transfer object for a bowler (name, team, address, phone).</summary>
public class BowlerDto
{
    public int BowlerId { get; set; }
    public string FirstName { get; set; } = null!;
    public string? MiddleInit { get; set; }
    public string LastName { get; set; } = null!;
    public string TeamName { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string City { get; set; } = null!;
    public string State { get; set; } = null!;
    public string Zip { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
}
