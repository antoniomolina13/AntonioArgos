using System;
using System.Collections.Generic;
using System.Text;

namespace AntonioArgos.Data
{
    public static class Constants
    {
        public const string DatabaseFilename = "argos.db3";

        public const SQLite.SQLiteOpenFlags Flags =
            SQLite.SQLiteOpenFlags.ReadWrite |
            SQLite.SQLiteOpenFlags.Create |
            SQLite.SQLiteOpenFlags.SharedCache;

        public static string DatabasePath =>
            Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);

        // ⭐ AÑADE ESTO ⭐
        public const string ApiKey = "gPbuPDlISrb6KGQAq4fc6lKxBDG3EyX98SUkoPCt";
    }
}
