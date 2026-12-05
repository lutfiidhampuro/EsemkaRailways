using EsemkaRailways.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EsemkaRailways.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PassengerController : ControllerBase
    {
        AppDbContext db;

        public PassengerController(AppDbContext db)
        {
            this.db = db;
        }

        [HttpGet]
        public IActionResult getAll()
        {
            var query = db.Passengers;
            return Ok(query);
        }

        [HttpGet("{id}")]
        public IActionResult getById(int id)
        {
            var query = db.Passengers.FirstOrDefault(x => x.PassengerId == id);

            if(query == null)
            {
                return NotFound(new { message = "Data Not Found!" });
            }
            return Ok(query);
        }

        public class createDto() 
        {
            public string firstName { get; set; }
            public string lastName { get; set; }
            public string email { get; set; }
            public string phoneNumber { get; set; }

        }


        [HttpPost]
        public IActionResult create(createDto dto)
        {
            var query = new Passenger();
            query.FirstName = dto.firstName;
            query.LastName = dto.lastName;
            query.Email = dto.email;
            query.PhoneNumber = dto.phoneNumber;

            if(dto.email != null || dto.phoneNumber != null)
            {
                return BadRequest(new { message = "Email/PhoneNumber is Already Registered" });
            }

            db.Passengers.Add(query);
            db.SaveChanges();

            return StatusCode(201, query);
        }

        [HttpPut("{id}")]
        public IActionResult update(int id, createDto dto)
        {
            var query = db.Passengers.FirstOrDefault(x => x.PassengerId == id);
            if(query == null)
            {
                return NotFound(new { message = "Data Not Found" });
            }

            query.FirstName = dto.firstName;
            query.LastName = dto.lastName;
            query.Email = dto.email;
            query.PhoneNumber = dto.phoneNumber;
            //if (dto.email != null )
            //{
            //    return BadRequest(new { message = "Email is Already Registered" });
            //}else if(dto.phoneNumber != null){
            //    return BadRequest(new { message = "PhoneNumber is Already Registered" });
            //}

            db.SaveChanges();
            return Ok(query);

        }

        [HttpDelete("{id}")]
        public IActionResult delete(int id)
        {
            var query = db.Passengers.FirstOrDefault(x => x.PassengerId == id);
            if (query == null)
            {
                return NotFound(new { message = "Data Not Found" });
            }

            db.Passengers.Remove(query);
            db.SaveChanges();
            return Ok(new {message = "Delete Data Success!"});
        }

    }
}
