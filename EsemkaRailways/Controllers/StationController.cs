using EsemkaRailways.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EsemkaRailways.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StationController : ControllerBase
    {
        AppDbContext db;

        public StationController(AppDbContext db)
        {
            this.db = db;
        }

        [HttpGet]
        public IActionResult getAll()
        {
            var query = db.Stations;
            return Ok(query);
        }

        [HttpGet("{id}")]
        public IActionResult getById(int id)
        {
            var query = db.Stations.FirstOrDefault(x => x.StationId == id);
            if (query == null)
            {
                return NotFound(new { message = "Data Not Found!" });
            }
            return Ok(query);
        }

        public class createStationDto()
        {
            public string StationName { get; set; }
            public string location { get; set; }
        }


        [HttpPost]
        public IActionResult create(createStationDto dto)
        {
            var query = new Station();
            query.StationName = dto.StationName;
            query.Location = dto.location;

            db.Stations.Add(query);
            db.SaveChanges();
            return StatusCode(201, query);
        }

        [HttpPut ("{id}")]
        public IActionResult update(int id, createStationDto dto)
        {
            var query = db.Stations.FirstOrDefault(x => x.StationId == id);
            if (query == null)
            {
                return NotFound(new { message = "Data Not Found!" });
            }

            query.StationName = dto.StationName;
            query.Location = dto.location;

            db.SaveChanges();
            return Ok(query);
        }

        [HttpDelete ("{id}")]
        public IActionResult delete(int id)
        {
            var query = db.Stations.FirstOrDefault(x => x.StationId == id);
            if (query == null)
            {
                return NotFound(new { message = "Data Not Found" });
            }

            db.Stations.Remove(query);
            db.SaveChanges();
            return Ok(new { message = "Delete Data Success" });
        }


    }
}
