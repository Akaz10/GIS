using NetTopologySuite.Geometries;

namespace GeoLog.API.Models
{
    public class LocationPoint
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        //Point tipi PostGIS geometry tipine dönüþecek
        public Point? Location { get; set; }
    }
}