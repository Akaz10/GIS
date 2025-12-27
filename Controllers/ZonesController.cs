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
    public class ZonesController : ControllerBase
    {
        private readonly GeoLogDbContext _context;

        public ZonesController(GeoLogDbContext context)
        {
            _context = context;
        }

        //BÖLGE OLUŞTURMA
        [HttpPost]
        public async Task<IActionResult> CreateZone([FromBody] ZoneDto dto)
        {
            if (dto.Coordinates.Count < 3)
                return BadRequest("Bir alan oluşturmak için en az 3 koordinat gereklidir.");

            var geometryFactory = NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326);

            var coords = dto.Coordinates.Select(c => new Coordinate(c.Longitude, c.Latitude)).ToList();

            if (!coords.First().Equals2D(coords.Last()))
            {
                coords.Add(coords.First());
            }

            var polygon = geometryFactory.CreatePolygon(coords.ToArray());

            var newZone = new OperationZone
            {
                Name = dto.Name,
                Area = polygon
            };

            _context.OperationZones.Add(newZone);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Bölge başarıyla oluşturuldu.", Id = newZone.Id });
        }

        //BÖLGENİN İÇİNDEKİ NOKTALAR
        [HttpGet("{zoneId}/contains")]
        public async Task<IActionResult> GetLocationsInZone(int zoneId)
        {
            var zone = await _context.OperationZones.FindAsync(zoneId);
            if (zone == null) return NotFound("Bölge bulunamadı.");

            var pointsInZone = await _context.Locations
                .Where(l => zone.Area.Contains(l.Location))
                .Select(l => new
                {
                    l.Name,
                    Latitude = l.Location.Y,
                    Longitude = l.Location.X
                })
                .ToListAsync();

            return Ok(new
            {
                ZoneName = zone.Name,
                PointCount = pointsInZone.Count,
                Points = pointsInZone
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllZones()
        {
            var zonesFromDb = await _context.OperationZones.ToListAsync();

            var zonesDto = zonesFromDb.Select(z => new
            {
                z.Id,
                z.Name,
                Coordinates = z.Area.Coordinates.Select(c => new { lat = c.Y, lng = c.X }).ToList()
            }).ToList();

            return Ok(zonesDto);
        }
    }
}