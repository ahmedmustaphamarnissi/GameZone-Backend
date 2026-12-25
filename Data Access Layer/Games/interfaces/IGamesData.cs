using Models.Data.enums;
using Models.Data.enums.Sorts;
using Models.DTO;
using Models.DTO.Filter;

namespace Data_Access_Layer;

public interface IGamesData
{
    // New releases
    Task<List<GameDTO>?> getNewReleasesAsync(int pageNumber, int pageSize);
    Task<List<GameDTO>?> getNewReleasesWithFilterAsync(NewReleasesFilterDTO filter);

    // Coming soon / free / special offers
    Task<List<GameDTO>?> getCommingSoonGamesAsync(int pageNumber, int pageSize);
    Task<List<GameDTO>?> getCommingSoonGamesWithFilterAsync(NewReleasesFilterDTO filter);
    Task<List<GameDTO>?> getFreeGamesWithFilterAsync(FreeGamesFilterDTO filter);
    Task<List<GameStoreDTO>?> GetSpecialOffersGamesWithFiltrationAsync(SpecialOffersFilter filter);

    // Trending and top sellers
    Task<List<shortGameDTO>> getTrendingGames();
    Task<List<GameStoreDTO>?> getTopSellersGamesAsync(int pageNumber, int pageSize);
    Task<List<GameStoreDTO>?> GetTopSellersGamesWithFiltrationAsync(TopSellersFilter filter);

    // Store
    Task<List<generalGameDTO>?> GetStoreGamesAsync(StoreCategoryType type, PublicStoreFiltrationRequest? filtration = null);
    Task<List<generalGameDTO>?> GetUserStoreGamesAsync(StoreCategoryType type, int? UserId = null, PublicStoreFiltrationRequest? filtration = null);
    Task<StoreEventDTO?> GetStoreEvent(int userId);
    Task<List<shortGameDTO>?> GetpublicStoreSearchGames(string search, int pageSize);

    // By category
    Task<List<GameStoreDTO>> GetGamesByCategorieIdWithFiltrationAsync(GamesByCategoriesFiltration filter);
    Task<FiltrationDataOfGamesByCategory> GetGamesByCategoryFiltrations(int Id);

    // By publisher
    Task<List<GameStoreDTO>> GetGamesByPublisherIdWithFiltrationAsync(GamesByPublisherFiltration filter);
    Task<FiltrationDataOfGamesByPublisher> GetGamesByPublisherFiltrations(int id);

    // By section
    Task<List<GameStoreDTO>> GetGamesBySectionWithFiltrationAsync(GamesBySectionFiltrations filter, int? UserId);
    Task<FiltrationDataOfGamesBySection> GetGamesBySectionFiltrations(UserStoreSectionType sectionType, int? UserId);

    // Single game
    Task<bool> CheckIfGameExist(int Id);
    Task<string?> GetGameNameAsync(int gameId);
    Task<GameHoverDTO?> GetHoverOnGameDataAsync(int Id);
    Task<GameDetailsDTO?> GetGameDetailsDataAsync(int Id, int? UserId = null);
    Task<UserGameData?> GetUserGameDataAsync(int GameId, int? UserId);
}