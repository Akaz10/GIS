namespace GeoLog.API.Models
{
    public class ZoneDto
    {
        public string Name { get; set; }

        //Enlem, Boylam listesi
        public List<CoordinateDto> Coordinates { get; set; }
    }

    public class CoordinateDto
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}