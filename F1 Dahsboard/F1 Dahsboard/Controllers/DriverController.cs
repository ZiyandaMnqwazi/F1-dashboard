using Dapper;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace F1DashboardApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DriversController : ControllerBase
    {
        private readonly IDbConnection _db;

        public DriversController(IDbConnection db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDrivers()
        {
            var sql = "SELECT DriverId, Forename, Surname, Nationality, Dob FROM Drivers ORDER BY Surname";
            var drivers = await _db.QueryAsync(sql);
            return Ok(drivers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDriverById(int id)
        {
            var sql = "SELECT DriverId, Forename, Surname, Nationality, Dob FROM Drivers WHERE DriverId = @Id";
            var driver = await _db.QuerySingleOrDefaultAsync(sql, new { Id = id });

            if (driver is null)
                return NotFound();

            return Ok(driver);
        }
    }
}