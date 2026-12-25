using Models.Data.enums;
using Models.DTO;
using Models.DTO.Auth;
using Models.DTO.Filter;

namespace Business_Layer;

public interface IGamesService
{
    // New releases
    Task<List<GameDTO>?> GetGamesNewReleasesAsync(int pageNumber, int pageSize);
    Task<List<GameDTO>?> getNewReleasesWithFilterAsync(NewReleasesFilterDTO filter);

    // Coming soon / free / special offers
    Task<List<GameDTO>?> GetCommingSoonGamesAsync(int pageNumber, int pageSize);
    Task<List<GameDTO>?> getCommingSoonGamesWithFilterAsync(NewReleasesFilterDTO filter);
    Task<List<GameDTO>?> getFreeGamesWithFilterAsync(FreeGamesFilterDTO filter);
    Task<List<GameStoreDTO>?> GetSpecialOffersGamesWithFiltrationAsync(SpecialOffersFilter filter);

    // Trending and top sellers
    Task<List<shortGameDTO>?> getTrendingGamesAsync();
    Task<List<GameStoreDTO>?> getTopSellersGamesAsync(int pageNumber, int pageSize);
    Task<List<GameStoreDTO>?> getTopSellersGamesWithFiltrationAsync(TopSellersFilter filter);

    // Store
    Task<PublicStoreDTO?> GetPublicStoreGamesAsync();
    Task<PublicStoreDTO?> GetPublicStoreGamesWithFiltrationAsync(PublicStoreFiltrationRequest? filtration = null);
    Task<UserStoreDTO?> GetUserStoreGamesAsync(int? UserId);
    Task<UserStoreDTO?> GetUserStoreGamesWithFiltrationAsync(int? UserId, PublicStoreFiltrationRequest? filtration = null);
    Task<List<shortGameDTO>?> GetpublicStoreSearchGames(string search, int pageSize);

    // By category
    Task<List<GameStoreDTO>?> GetGamesByCategoryIdWithFiltrationAsync(GamesByCategoriesFiltration filter);
    Task<FiltrationDataOfGamesByCategory?> GetGamesByCategoryFiltrations(int Id);

    // By publisher
    Task<List<GameStoreDTO>?> GetGamesByPublisherIdWithFiltrationAsync(GamesByPublisherFiltration filter);
    Task<FiltrationDataOfGamesByPublisher?> GetGamesByPublisherFiltrations(int Id);

    // By section
    Task<List<GameStoreDTO>?> GetGamesBySectionWithFiltrationAsync(GamesBySectionFiltrations filter, int? UserId);
    Task<FiltrationDataOfGamesBySection?> GetGamesBySectionFiltrations(UserStoreSectionType sectionType, int? UserId);

    // Single game
    Task<bool> CheckIfGameExist(int Id);
    Task<GameHoverDTO?> GetHoverOnGameDataAsync(int Id);
    Task<GameDetailsDTO?> GetGameDetailsAsync(int Id, int? UserId = null);
}