using System;
using System.Collections.Generic;
using System.Text;
using AntonioArgos.Models;
using SQLite;

namespace AntonioArgos.Data
{
    public class ArgosDatabase
    {
        private SQLiteAsyncConnection _db;

        private async Task Init()
        {
            if (_db != null)
                return;

            _db = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);

            // Crear tablas
            await _db.CreateTableAsync<User>();
            await _db.CreateTableAsync<Favorite>();
            await _db.CreateTableAsync<Alert>();
            await _db.CreateTableAsync<Asteroid>();
            await _db.CreateTableAsync<KpRecord>();
            await _db.CreateTableAsync<Satellite>();
        }

        // -------------------------
        // USUARIOS
        // -------------------------
        public async Task<User> GetUserAsync(string username)
        {
            await Init();
            return await _db.Table<User>()
                            .Where(u => u.Username == username)
                            .FirstOrDefaultAsync();
        }

        public async Task<int> SaveUserAsync(User user)
        {
            await Init();
            return await _db.InsertAsync(user);
        }

        // -------------------------
        // ASTEROIDES
        // -------------------------
        public async Task SaveAsteroidsAsync(IEnumerable<Asteroid> list)
        {
            await Init();
            await _db.DeleteAllAsync<Asteroid>();
            await _db.InsertAllAsync(list);
        }

        public async Task<List<Asteroid>> GetAsteroidsAsync()
        {
            await Init();
            return await _db.Table<Asteroid>().ToListAsync();
        }

        // -------------------------
        // ÍNDICE KP
        // -------------------------
        public async Task SaveKpAsync(IEnumerable<KpRecord> list)
        {
            await Init();
            await _db.DeleteAllAsync<KpRecord>();
            await _db.InsertAllAsync(list);
        }

        public async Task<List<KpRecord>> GetKpAsync()
        {
            await Init();
            return await _db.Table<KpRecord>()
                            .OrderByDescending(x => x.TimeTag)
                            .ToListAsync();
        }

        // -------------------------
        // SATÉLITES
        // -------------------------
        public async Task SaveSatellitesAsync(IEnumerable<Satellite> list)
        {
            await Init();
            await _db.DeleteAllAsync<Satellite>();
            await _db.InsertAllAsync(list);
        }

        public async Task<List<Satellite>> GetSatellitesAsync()
        {
            await Init();
            return await _db.Table<Satellite>().ToListAsync();
        }

        // -------------------------
        // FAVORITOS
        // -------------------------
        public async Task<int> SaveFavoriteAsync(Favorite fav)
        {
            await Init();
            return await _db.InsertAsync(fav);
        }

        public async Task<List<Favorite>> GetFavoritesAsync()
        {
            await Init();
            return await _db.Table<Favorite>().ToListAsync();
        }

        public async Task<int> DeleteFavoriteAsync(Favorite fav)
        {
            await Init();
            return await _db.DeleteAsync(fav);
        }



        // -------------------------
        // ALERTAS
        // -------------------------
        public async Task SaveAlertAsync(Alert alert)
        {
            await Init();
            await _db.InsertAsync(alert);
        }

        public async Task<List<Alert>> GetAlertsAsync(int userId)
        {
            await Init();
            return await _db.Table<Alert>()
                            .Where(a => a.UserId == userId)
                            .ToListAsync();
        }
    }

}
