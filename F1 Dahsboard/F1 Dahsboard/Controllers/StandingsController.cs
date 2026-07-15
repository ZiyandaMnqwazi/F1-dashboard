using Dapper;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace F1_Dahsboard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StandingsController : Controller
    {

            private readonly IDbConnection _db;

            public StandingsController(IDbConnection db)
            {
                _db = db;
            }

            [HttpGet("drivers")]
            public async Task<IActionResult> GetDriverStandings(
                [FromQuery] int? year = null,
                [FromQuery] int? raceId = null)
            {
                var sql = @"
                SELECT
                    ds.DriverStandingsId,
                    ra.RaceId, ra.Name AS RaceName, ra.Year, ra.Round,
                    d.DriverId, d.Forename, d.Surname,
                    ds.Points, ds.Position, ds.PositionText, ds.Wins
                FROM DriverStandings ds
                JOIN Races ra ON ds.RaceId = ra.RaceId
                JOIN Drivers d ON ds.DriverId = d.DriverId
                WHERE (@Year IS NULL OR ra.Year = @Year)
                  AND (@RaceId IS NULL OR ds.RaceId = @RaceId)
                ORDER BY ra.Year DESC, ra.Round, ds.Position";

                var standings = await _db.QueryAsync(sql, new { Year = year, RaceId = raceId });
                return Ok(standings);
            }

            [HttpGet("constructors")]
            public async Task<IActionResult> GetConstructorStandings(
                [FromQuery] int? year = null,
                [FromQuery] int? raceId = null)
            {
                var sql = @"
                SELECT
                    cs.ConstructorStandingsId,
                    ra.RaceId, ra.Name AS RaceName, ra.Year, ra.Round,
                    con.ConstructorId, con.Name AS ConstructorName,
                    cs.Points, cs.Position, cs.PositionText, cs.Wins
                FROM ConstructorStandings cs
                JOIN Races ra ON cs.RaceId = ra.RaceId
                JOIN Constructors con ON cs.ConstructorId = con.ConstructorId
                WHERE (@Year IS NULL OR ra.Year = @Year)
                  AND (@RaceId IS NULL OR cs.RaceId = @RaceId)
                ORDER BY ra.Year DESC, ra.Round, cs.Position";

                var standings = await _db.QueryAsync(sql, new { Year = year, RaceId = raceId });
                return Ok(standings);
            }
       
}
}
