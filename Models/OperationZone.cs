using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations;

namespace GeoLog.API.Models
{
    public class OperationZone
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        //Haritada çizilen kapalı alan olacak
        public Polygon? Area { get; set; }
    }
}