using Models.DTO;

namespace Data_Access_Layer;

public interface IPurshasedGamesData
{
    Task<bool> IsGamePurshased(int GameId, int UserId);
    Task<List<LibraryGameItemDTO>?> GetPurchasedGames(int? userId);
    Task<GameInLibraryDetails?> GetPurchasedGameDetails(int gameId, int? userId);
    Task<PurshasedHistoryDTO?> GetPurshasedHistoryAsync(PurshasedHistoryRequest request, int? userId);
    Task<bool> PerformActionOnFavoriteGame(int userId, int GameId, bool IsToFavorite);
    Task<bool?> PurchaseAGameAsync(int userId, int GameId, int paymentId);
    Task<PurchaseCredentials?> GetUserPurchaseCredentials(int userId, int gameId);
}
