using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace AntonioArgos.Models
{
    public class Alert
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int UserId { get; set; }
        public string Message { get; set; }
        public DateTime Date { get; set; }
    }

}
