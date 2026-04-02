using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace AntonioArgos.Models
{
    public class Satellite
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int SatId { get; set; }
        public string Name { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double AltitudeKm { get; set; }
        public double VelocityKmh { get; set; }

        public DateTime Timestamp { get; set; }
    }

}
