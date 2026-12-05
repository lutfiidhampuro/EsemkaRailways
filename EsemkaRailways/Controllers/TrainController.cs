using EsemkaRailways.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static EsemkaRailways.Controllers.PassengerController;

namespace EsemkaRailways.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrainController : ControllerBase
    {
        AppDbContext db;

        public TrainController(AppDbContext db)
        {
            this.db = db;
        }

        [HttpGet]
        public IActionResult getAll()
        {
            var query = db.Trains;
            return Ok(query);
        }

        [HttpGet("{id}")]
        public IActionResult getById(int id)
        {
            var query = db.Trains.FirstOrDefault(x => x.TrainId == id);

            if (query == null)
            {
                return NotFound(new { message = "Data Not Found!" });
            }
            return Ok(query);
        }

        public class createTrainDto()
        {
            public string TrainName { get; set; }
            public int Capacity { get; set; }
            public string Type { get; set; }

        }


        [HttpPost]
        public IActionResult create(createTrainDto dto)
        {
            var query = new Train();
            query.TrainName = dto.TrainName;
            query.Capacity = dto.Capacity;
            query.Type = dto.Type;

            if (dto.Type != "Express" && dto.Type != "Local")
            {
                return BadRequest(new { message = "The type must be either “Express” or “Local”" });
            }

            db.Trains.Add(query);
            db.SaveChanges();

            return StatusCode(201, query);
        }

        [HttpPut("{id}")]
        public IActionResult update(int id, createTrainDto dto)
        {
            var query = db.Trains.FirstOrDefault(x => x.TrainId == id);
            if (query == null)
            {
                return NotFound(new { message = "Data Not Found" });
            }

            query.TrainName = dto.TrainName;
            query.Capacity = dto.Capacity;
            query.Type = dto.Type;

            if (dto.Type != "Express" && dto.Type != "Local")
            {
                return BadRequest(new { message = "The type must be either “Express” or “Local”" });
            }

            db.SaveChanges();
            return Ok(query);

        }

        [HttpDelete("{id}")]
        public IActionResult delete(int id)
        {
            var query = db.Trains.FirstOrDefault(x => x.TrainId == id);
            if (query == null)
            {
                return NotFound(new { message = "Data Not Found" });
            }

            db.Trains.Remove(query);
            db.SaveChanges();
            return Ok(new { message = "Delete Data Success!" });
        }
    }
}
