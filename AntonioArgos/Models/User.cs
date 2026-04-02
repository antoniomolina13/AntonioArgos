using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace AntonioArgos.Models
{
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Username { get; set; }
        public string Password { get; set; }
    }

}
