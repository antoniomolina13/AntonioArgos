using AntonioArgos.Data;
using AntonioArgos.Models;

namespace AntonioArgos.Services
{
    public class FavoriteService
    {
        private readonly ArgosDatabase _db;

        public FavoriteService(ArgosDatabase db)
        {
            _db = db;
        }

        public Task<List<Favorite>> GetFavoritesAsync()
        {
            return _db.GetFavoritesAsync();
        }

        public Task<int> AddFavoriteAsync(Favorite fav)
        {
            return _db.SaveFavoriteAsync(fav);
        }

        public Task<int> DeleteFavoriteAsync(Favorite fav)
        {
            return _db.DeleteFavoriteAsync(fav);
        }
    }
}
