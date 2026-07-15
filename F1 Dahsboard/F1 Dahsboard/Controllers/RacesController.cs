using Dapper;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace F1_Dahsboard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RacesController : Controller
    {
       
            private readonly IDbConnection _db;

            public RacesController(IDbConnection db)
            {
                _db = db;
            }

            [HttpGet]
            public async Task<IActionResult> GetAllRaces([FromQuery] int? year = null)
            {
                var sql = @"
                SELECT r.RaceId, r.Year, r.Round, r.Name, r.RaceDate,
                       c.Name AS CircuitName, c.Country
                FROM Races r
                JOIN Circuits c ON r.CircuitId = c.CircuitId
                WHERE (@Year IS NULL OR r.Year = @Year)
                ORDER BY r.Year DESC, r.Round";

                var races = await _db.QueryAsync(sql, new { Year = year });
                return Ok(races);
            }

            [HttpGet("{id}")]
            public async Task<IActionResult> GetRaceById(int id)
            {
                var sql = @"
                SELECT r.RaceId, r.Year, r.Round, r.Name, r.RaceDate,
                       c.Name AS CircuitName, c.Country, c.Location
                FROM Races r
                JOIN Circuits c ON r.CircuitId = c.CircuitId
                WHERE r.RaceId = @Id";

                var race = await _db.QuerySingleOrDefaultAsync(sql, new { Id = id });

                if (race is null)
                    return NotFound();

                return Ok(race);
            }
        
    
}
}
