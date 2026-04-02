using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace AntonioArgos.Models
{
    public class Favorite
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int UserId { get; set; }
        public string ApiId { get; set; }
        public string Type { get; set; } // "Asteroide", "Satélite", "Aurora"
    }

}
