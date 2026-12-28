using Models.DTO;

namespace Business_Layer;

// Introduced so WishlistController can inject IPurshasedGamesService
// instead of creating `new clsPurshasedGames(_config)` manually.
public interface IPurshasedGamesService
{
    Task<bool> IsGamePurshased(int GameId, int UserId);
    Task<List<LibraryGameItemDTO>?> GetPurchasedGames(int? userId);
    Task<GameInLibraryDetails?> GetPurchasedGameDetailsAsync(int gameId, int? userId);
    Task<PurshasedHistoryDTO?> GetPurshasedHistoryAsync(PurshasedHistoryRequest request, int? userId);
    Task<bool> PerformActionOnFavoriteGame(int userId, int GameId, bool IsToFavorite);
    Task<bool?> PurchaseAGameAsync(int userId, int GameId, int paymentId, bool isGift = false);
    Task<PurchaseCredentials?> GetUserPurchaseCredentials(int userId, int gameId);
}
