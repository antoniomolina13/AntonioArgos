using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace AntonioArgos.Models
{
    

    public class Asteroid
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string NeoId { get; set; }
        public string Name { get; set; }

        public double DiameterMin { get; set; }
        public double DiameterMax { get; set; }

        public double VelocityKms { get; set; }
        public double MissDistanceKm { get; set; }

        public DateTime CloseApproachDate { get; set; }
    }

}
