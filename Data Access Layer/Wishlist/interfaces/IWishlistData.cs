using Models.DTO;
using Models.DTO.Filter;

namespace Data_Access_Layer;

public interface IWishlistData
{
    Task<bool> IsGameInWishList(int GameId, int UserId);
    Task<bool> AddGameToWishList(int GameId, int UserId);
    Task<bool> RemoveGameFromWishList(int GameId, int UserId);
    Task<List<generalGameDTO>?> GetWishListGamesAsync(WishListRequest filter, int? UserId);
    Task<WishListGamesDTO?> GetWishListGamesBySearchAsync(WishListBySearchRequest request, int? UserId);
    Task<FiltrationDataOfGamesBySection> GetWishListGamesFiltrations(int? UserId);
}
