using EsemkaRailways.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EsemkaRailways.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        AppDbContext db;

        public TicketController(AppDbContext db)
        {
            this.db = db;
        }

        [HttpGet("Schedule{passengerId}")]
        public IActionResult GetAll(int passengerId, int? trainId = null, DateTime? departureDate = null)
        {
            var query = db.Tickets.Where(x => x.PassengerId == passengerId);

            if (trainId.HasValue)
            {
                query = query.Where(x => x.Schedule.TrainId == trainId.Value);
            }

            if (departureDate.HasValue)
            {
                query = query.Where(x => x.Schedule.DepartureTime.Value.Date == departureDate.Value.Date);
            }

            if (query == null)
            {
                return NotFound(new { message = "Data Not Found" });
            }

            var result = query.Select(x => new
            {
                x.PassengerId,
                x.TicketId,
                x.ScheduleId,
                x.Schedule.TrainId,
                x.Schedule.DepartureTime,
                x.SeatNumber
            });

            return Ok(result);
        }

        public class createTicketDto() 
        {
            public int PassengerId { get; set; }
            public int ScheduleId { get; set; }
            public List<string> Seats { get; set; } = new();
        }


        [HttpPost]
        public IActionResult create(createTicketDto dto)
        {
            if (dto.Seats == null || dto.Seats.Count == 0)
            {
                return BadRequest(new { message = "Seats cannot be empty" });
            }

            bool passengerExists = db.Passengers.Any(x => x.PassengerId == dto.PassengerId);
            bool scheduleExists = db.Schedules.Any(x => x.ScheduleId == dto.ScheduleId);

            if(!passengerExists || !scheduleExists)
            {
                return BadRequest(new { message = "Invalid PassengerId or ScheduleId" });
            }

            if(dto.Seats.Count != dto.Seats.Distinct().Count())
            {
                return BadRequest(new { message = "Duplicate seat numbers in request" });
            }

            var query = new List<Ticket>();

            foreach(var seat in dto.Seats)
            {
                bool seatTaken = db.Tickets.Any(x => x.ScheduleId == dto.ScheduleId && x.SeatNumber == seat);
                if (seatTaken)
                {
                    return BadRequest(new { message = $"Seat {seat} is already taken" });
                }

                query.Add(new Ticket { PassengerId = dto.PassengerId, ScheduleId = dto.ScheduleId, SeatNumber = seat });
            }

            db.Tickets.AddRange(query);
            db.SaveChanges();

            var results = query.Select(x => new { 
                x.PassengerId,
                x.ScheduleId,
                x.SeatNumber
            });

            return StatusCode(201, results);

        }
    }
}
