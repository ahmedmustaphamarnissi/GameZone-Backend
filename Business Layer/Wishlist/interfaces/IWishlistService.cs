using Models.DTO;
using Models.DTO.Filter;

namespace Business_Layer;

// Interface for the Wishlist Business Layer so WishlistController depends on
// an abstraction rather than the concrete clsWishlist class.
public interface IWishlistService
{
    Task<bool> IsGameInWishList(int GameId, int UserId);
    Task<bool> AddGameToWishList(int GameId, int UserId);
    Task<bool> RemoveGameFromWishList(int GameId, int UserId);
    Task<FiltrationDataOfGamesBySection> GetWishListGamesFiltrations(int? UserId);
    Task<List<generalGameDTO>?> GetWishListGamesAsync(WishListRequest filter, int? UserId);
    Task<WishListGamesDTO?> GetWishListGamesBySearchAsync(WishListBySearchRequest request, int? UserId);
}
