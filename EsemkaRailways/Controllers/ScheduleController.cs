using EsemkaRailways.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static EsemkaRailways.Controllers.StationController;

namespace EsemkaRailways.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScheduleController : ControllerBase
    {
        AppDbContext db;

        public ScheduleController (AppDbContext db)
        {
            this.db = db;
        }

        [HttpGet]
        public IActionResult getAll()
        {
            var query = db.Schedules;
            return Ok(query);
        }

        [HttpGet("{id}")]
        public IActionResult getById(int id)
        { 
            var query = db.Schedules.FirstOrDefault(x=> x.ScheduleId == id);
            if (query == null)
            {
                return NotFound(new { message = "Data Not Found!" });
            }

            return Ok(query);
        }

        public class createScheduleDto()
        {
            public int TrainId { get; set; }
            public int DepartureStationId { get; set; }
            public int ArrivalStationId { get; set; }
            public DateTime DepartureTime { get; set; }
            public DateTime ArrivalTime { get; set; }
        }

        [HttpPost]
        public IActionResult create(createScheduleDto dto)
        {
            var query = new Schedule();
            query.TrainId = dto.TrainId;
            query.DepartureStationId = dto.DepartureStationId;
            query.ArrivalStationId = dto.ArrivalStationId;
            query.DepartureTime = dto.DepartureTime;
            query.ArrivalTime = dto.ArrivalTime;

            if (dto.DepartureTime >= dto.ArrivalTime)
            {
                return BadRequest(new { message = "DepartureTime must be before ArrivalTime" });
            }

            if (dto.DepartureTime.Date != dto.ArrivalTime.Date)
            {
                return BadRequest(new { message = "DepartureTime must be on the same day as ArrivalTime" });
            }

            bool trainExist = db.Trains.Any(x => x.TrainId == dto.TrainId);
            bool depStationExist = db.Stations.Any(x => x.StationId == dto.DepartureStationId);
            bool arrStationExist = db.Stations.Any(x => x.StationId == dto.ArrivalStationId);

            if (!trainExist || !depStationExist || !arrStationExist)
            {
                return BadRequest(new { message = "Invalid TrainId or StationId" });
            }

            db.Schedules.Add(query);
            db.SaveChanges();
            return StatusCode(201, query);
        }

        [HttpPut("{id}")]
        public IActionResult update(createScheduleDto dto, int id)
        {
            var query = db.Schedules.FirstOrDefault(x => x.ScheduleId == id);
            if (query == null)
            {
                return NotFound(new { message = "Data Not Found!" });
            }

            query.TrainId = dto.TrainId;
            query.DepartureStationId = dto.DepartureStationId;
            query.ArrivalStationId = dto.ArrivalStationId;
            query.DepartureTime = dto.DepartureTime;
            query.ArrivalTime = dto.ArrivalTime;

            return Ok(query);
        }


        [HttpDelete("{id}")]
        public IActionResult delete(int id)
        {
            var query = db.Schedules.FirstOrDefault(x => x.ScheduleId == id);
            if (query == null)
            {
                return NotFound(new { message = "Data Not Found" });
            }

            db.Schedules.Remove(query);
            db.SaveChanges();
            return Ok(new { message = "Delete Success" });
        }
    }
}
