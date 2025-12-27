using GeoLog.API.Data;
using GeoLog.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite;
using NetTopologySuite.Geometries;

namespace GeoLog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationsController : ControllerBase
    {
        private readonly GeoLogDbContext _context;

        public LocationsController(GeoLogDbContext context)
        {
            _context = context;
        }

        //api/locations
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var locations = await _context.Locations
                .Select(l => new
                {
                    l.Id,
                    l.Name,
                    Latitude = l.Location.Y,
                    Longitude = l.Location.X
                })
                .ToListAsync();

            return Ok(locations);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LocationDto dto)
        {
            var geometryFactory = NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326);
            var point = geometryFactory.CreatePoint(new Coordinate(dto.Longitude, dto.Latitude));

            var newLocation = new LocationPoint
            {
                Name = dto.Name,
                Location = point
            };

            _context.Locations.Add(newLocation);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Mekansal veri baþarýyla kaydedildi!", Id = newLocation.Id });
        }
    }
}