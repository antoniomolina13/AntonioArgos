using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace AntonioArgos.Models
{
    public class KpRecord
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public DateTime TimeTag { get; set; }
        public int KpIndex { get; set; }
        public double EstimatedKp { get; set; }
        public string KpCode { get; set; }
    }

}
