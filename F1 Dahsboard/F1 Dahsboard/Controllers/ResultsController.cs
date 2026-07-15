using Dapper;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace F1_Dahsboard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResultsController : Controller
    {

            private readonly IDbConnection _db;

            public ResultsController(IDbConnection db)
            {
                _db = db;
            }

            [HttpGet]
            public async Task<IActionResult> GetResults(
                [FromQuery] int? raceId = null,
                [FromQuery] int? driverId = null,
                [FromQuery] int? year = null)
            {
                var sql = @"
                SELECT
                    res.ResultId,
                    ra.RaceId, ra.Name AS RaceName, ra.Year, ra.Round,
                    d.DriverId, d.Forename, d.Surname,
                    con.ConstructorId, con.Name AS ConstructorName,
                    res.Grid, res.Position, res.PositionText, res.Points,
                    res.Laps, res.RaceTime, res.FastestLapTime,
                    st.Status
                FROM Results res
                JOIN Races ra ON res.RaceId = ra.RaceId
                JOIN Drivers d ON res.DriverId = d.DriverId
                JOIN Constructors con ON res.ConstructorId = con.ConstructorId
                JOIN Status st ON res.StatusId = st.StatusId
                WHERE (@RaceId IS NULL OR res.RaceId = @RaceId)
                  AND (@DriverId IS NULL OR res.DriverId = @DriverId)
                  AND (@Year IS NULL OR ra.Year = @Year)
                ORDER BY ra.Year DESC, ra.Round, res.PositionOrder";

                var results = await _db.QueryAsync(sql, new { RaceId = raceId, DriverId = driverId, Year = year });
                return Ok(results);
            }

}
}
