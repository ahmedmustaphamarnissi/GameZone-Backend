using Data_Access_Layer;
using Microsoft.Extensions.Configuration;
using Models.Data.enums;
using Models.DTO;
using Models.DTO.Auth;
using Models.DTO.Filter;

namespace Business_Layer;

public class clsGames : IGamesService
{
    private readonly IGamesData _gamesData;
    private readonly ICategoriesData _categoriesData;
    private readonly ICompaniesData _companiesData;
    private readonly IDevicesData _devicesData;
    private readonly IFeatureData _featureData;
    private readonly ILanguageData _languageData;

    public clsGames(
        IGamesData gamesData,
        ICategoriesData categoriesData,
        ICompaniesData companiesData,
        IDevicesData devicesData,
        IFeatureData featureData,
        ILanguageData languageData)
    {
        _gamesData = gamesData;
        _categoriesData = categoriesData;
        _companiesData = companiesData;
        _devicesData = devicesData;
        _featureData = featureData;
        _languageData = languageData;
    }

    public clsGames(IConfiguration config) : this(
        new GamesData(config),
        new CategoriesData(config),
        new CompaniesData(config),
        new DevicesData(config),
        new FeatureData(config),
        new languageData(config))
    {
    }

    public async Task<List<GameDTO>?> GetGamesNewReleasesAsync(int pageNumber, int pageSize)
    {
        List<GameDTO>? games = await _gamesData.getNewReleasesAsync(pageNumber, pageSize);
        if (games == null)
            throw new ArgumentException("new games are not found");
        return games;
    }

    public async Task<List<GameDTO>?> getNewReleasesWithFilterAsync(NewReleasesFilterDTO filter)
    {
        List<GameDTO>? games = await _gamesData.getNewReleasesWithFilterAsync(filter);
        if (games == null)
            throw new ArgumentException("new games are not found");
        return games;
    }

    public async Task<List<GameDTO>?> GetCommingSoonGamesAsync(int pageNumber, int pageSize)
    {
        List<GameDTO>? games = await _gamesData.getCommingSoonGamesAsync(pageNumber, pageSize);
        if (games == null)
            throw new ArgumentException("new games are not found");
        return games;
    }

    public async Task<List<GameDTO>?> getCommingSoonGamesWithFilterAsync(NewReleasesFilterDTO filter)
    {
        List<GameDTO>? games = await _gamesData.getCommingSoonGamesWithFilterAsync(filter);
        if (games == null)
            throw new ArgumentException("new games are not found");
        return games;
    }
    public async Task<List<shortGameDTO>?> getTrendingGamesAsync()
    {
        List<shortGameDTO>? games = await _gamesData.getTrendingGames();
        if (games == null)
            throw new ArgumentException("new games are not found");
        return games;
    }
    public async Task<List<GameStoreDTO>?> getTopSellersGamesAsync(int pageNumber, int pageSize)
    {
        List<GameStoreDTO>? games = await _gamesData.getTopSellersGamesAsync(pageNumber, pageSize);
        if (games == null)
            throw new ArgumentException("top sellers games are not found");
        return games;
    }

    public async Task<List<GameStoreDTO>?> getTopSellersGamesWithFiltrationAsync(TopSellersFilter filter)
    {
        List<GameStoreDTO>? games = await _gamesData.GetTopSellersGamesWithFiltrationAsync(filter);
        if (games == null)
            throw new ArgumentException("top sellers games are not found");
        return games;
    }
    public async Task<PublicStoreDTO?> GetPublicStoreGamesAsync()
    {
        PublicStoreDTO result = new PublicStoreDTO();
        result.specialOffers = await _gamesData.GetStoreGamesAsync(Models.Data.enums.StoreCategoryType.specialOffers);
        result.freeGames = await _gamesData.GetStoreGamesAsync(Models.Data.enums.StoreCategoryType.freeGames);
        result.topSellers = await _gamesData.GetStoreGamesAsync(Models.Data.enums.StoreCategoryType.topSellers);
        result.newReleases = await _gamesData.GetStoreGamesAsync(Models.Data.enums.StoreCategoryType.newReleases);
        result.commingSoon = await _gamesData.GetStoreGamesAsync(Models.Data.enums.StoreCategoryType.commingSoon);
        result.filtrations.categories = await _categoriesData.GetCategoriesAsync();
        result.filtrations.companies = await _companiesData.getAllCompaniesAsync();
        result.filtrations.devices = await _devicesData.getAllDevicesAsync();
        result.filtrations.features = await _featureData.GetAllFeaturesAsync();
        result.filtrations.languages = await _languageData.GetAllLanguagesAsync();
        return result;
    }

    public async Task<UserStoreDTO?> GetUserStoreGamesAsync(int? UserId)
    {

        UserStoreDTO result = new UserStoreDTO();
        result.specialOffers = await _gamesData.GetUserStoreGamesAsync(Models.Data.enums.StoreCategoryType.specialOffers, UserId);
        result.freeGames = await _gamesData.GetUserStoreGamesAsync(Models.Data.enums.StoreCategoryType.freeGames, UserId);
        result.topSellers = await _gamesData.GetUserStoreGamesAsync(Models.Data.enums.StoreCategoryType.topSellers, UserId);
        result.newReleases = await _gamesData.GetUserStoreGamesAsync(Models.Data.enums.StoreCategoryType.newReleases, UserId);
        result.commingSoon = await _gamesData.GetUserStoreGamesAsync(Models.Data.enums.StoreCategoryType.commingSoon, UserId);
        result.wishList = await _gamesData.GetUserStoreGamesAsync(Models.Data.enums.StoreCategoryType.wishList, UserId);
        result.recommendedForYou = await _gamesData.GetUserStoreGamesAsync(Models.Data.enums.StoreCategoryType.recomended, UserId);
        result.hiddenGems = await _gamesData.GetUserStoreGamesAsync(Models.Data.enums.StoreCategoryType.hidden, UserId);
        result.dealsForYou = await _gamesData.GetUserStoreGamesAsync(Models.Data.enums.StoreCategoryType.deals, UserId);
        result.updatedGames = await _gamesData.GetUserStoreGamesAsync(Models.Data.enums.StoreCategoryType.updated, UserId);
        result.eventStore = await _gamesData.GetStoreEvent(UserId ?? -1);
        result.filtrations.categories = await _categoriesData.GetCategoriesAsync();
        result.filtrations.companies = await _companiesData.getAllCompaniesAsync();
        result.filtrations.devices = await _devicesData.getAllDevicesAsync();
        result.filtrations.features = await _featureData.GetAllFeaturesAsync();
        result.filtrations.languages = await _languageData.GetAllLanguagesAsync();
        return result;
    }

    public async Task<UserStoreDTO?> GetUserStoreGamesWithFiltrationAsync(int? UserId, PublicStoreFiltrationRequest? filtration = null)
    {
        UserStoreDTO result = new UserStoreDTO();
        result.specialOffers = await _gamesData.GetUserStoreGamesAsync(Models.Data.enums.StoreCategoryType.specialOffers, UserId, filtration);
        result.freeGames = await _gamesData.GetUserStoreGamesAsync(Models.Data.enums.StoreCategoryType.freeGames, UserId, filtration);
        result.topSellers = await _gamesData.GetUserStoreGamesAsync(Models.Data.enums.StoreCategoryType.topSellers, UserId, filtration);
        result.newReleases = await _gamesData.GetUserStoreGamesAsync(Models.Data.enums.StoreCategoryType.newReleases, UserId, filtration);
        result.commingSoon = await _gamesData.GetUserStoreGamesAsync(Models.Data.enums.StoreCategoryType.commingSoon, UserId, filtration);
        result.wishList = await _gamesData.GetUserStoreGamesAsync(Models.Data.enums.StoreCategoryType.wishList, UserId, filtration);
        result.recommendedForYou = await _gamesData.GetUserStoreGamesAsync(Models.Data.enums.StoreCategoryType.recomended, UserId, filtration);
        result.hiddenGems = await _gamesData.GetUserStoreGamesAsync(Models.Data.enums.StoreCategoryType.hidden, UserId, filtration);
        result.dealsForYou = await _gamesData.GetUserStoreGamesAsync(Models.Data.enums.StoreCategoryType.deals, UserId, filtration);
        result.updatedGames = await _gamesData.GetUserStoreGamesAsync(Models.Data.enums.StoreCategoryType.updated, UserId, filtration);
        return result;
    }
    public async Task<PublicStoreDTO?> GetPublicStoreGamesWithFiltrationAsync(PublicStoreFiltrationRequest? filtration = null)
    {
        PublicStoreDTO result = new PublicStoreDTO();
        result.specialOffers = await _gamesData.GetStoreGamesAsync(Models.Data.enums.StoreCategoryType.specialOffers, filtration);
        result.freeGames = await _gamesData.GetStoreGamesAsync(Models.Data.enums.StoreCategoryType.freeGames, filtration);
        result.topSellers = await _gamesData.GetStoreGamesAsync(Models.Data.enums.StoreCategoryType.topSellers, filtration);
        result.newReleases = await _gamesData.GetStoreGamesAsync(Models.Data.enums.StoreCategoryType.newReleases, filtration);
        result.commingSoon = await _gamesData.GetStoreGamesAsync(Models.Data.enums.StoreCategoryType.commingSoon, filtration);
        return result;
    }

    public async Task<List<shortGameDTO>?> GetpublicStoreSearchGames(string search, int pageSize)
    {
        var result = await _gamesData.GetpublicStoreSearchGames(search, pageSize);
        if (result == null)
            throw new ArgumentException("no games avilable");
        return result;
    }

    public async Task<List<GameDTO>?> getFreeGamesWithFilterAsync(FreeGamesFilterDTO filter)
    {
        List<GameDTO>? games = await _gamesData.getFreeGamesWithFilterAsync(filter);
        if (games == null)
            throw new ArgumentException("free games are not found");
        return games;
    }
    public async Task<List<GameStoreDTO>?> GetSpecialOffersGamesWithFiltrationAsync(SpecialOffersFilter filter)
    {
        List<GameStoreDTO>? games = await _gamesData.GetSpecialOffersGamesWithFiltrationAsync(filter);
        if (games == null)
            throw new ArgumentException("speacial offers games are not found");
        return games;
    }
    public async Task<List<GameStoreDTO>?> GetGamesByCategoryIdWithFiltrationAsync(GamesByCategoriesFiltration filter)
    {
        List<GameStoreDTO>? games = await _gamesData.GetGamesByCategorieIdWithFiltrationAsync(filter);
        if (games == null)
            throw new ArgumentException("games in this category are not found");
        return games;
    }
    public async Task<List<GameStoreDTO>?> GetGamesByPublisherIdWithFiltrationAsync(GamesByPublisherFiltration filter)
    {
        List<GameStoreDTO>? games = await _gamesData.GetGamesByPublisherIdWithFiltrationAsync(filter);
        if (games == null)
            throw new ArgumentException("games created with this publisher are not found");
        return games;
    }
    public async Task<FiltrationDataOfGamesByCategory?> GetGamesByCategoryFiltrations(int Id)
    {
        FiltrationDataOfGamesByCategory? filtration = await _gamesData.GetGamesByCategoryFiltrations(Id);
        if (filtration == null)
            throw new ArgumentException("filtration of catgory games are not found");
        return filtration;
    }
    public async Task<FiltrationDataOfGamesByPublisher?> GetGamesByPublisherFiltrations(int Id)
    {
        FiltrationDataOfGamesByPublisher? filtration = await _gamesData.GetGamesByPublisherFiltrations(Id);
        if (filtration == null)
            throw new ArgumentException("filtration of publicher games are not found");
        return filtration;
    }

    public async Task<bool> CheckIfGameExist(int Id)
    {
        return await _gamesData.CheckIfGameExist(Id);
    }

    public async Task<GameHoverDTO?> GetHoverOnGameDataAsync(int Id)
    {
        GameHoverDTO? gameHoverData = await _gamesData.GetHoverOnGameDataAsync(Id);
        if (gameHoverData == null)
            throw new ArgumentException("game hover data is not found");
        return gameHoverData;
    }

    public async Task<GameDetailsDTO?> GetGameDetailsAsync(int Id, int? UserId = null)
    {
        GameDetailsDTO? gameDetails = await _gamesData.GetGameDetailsDataAsync(Id, UserId);
        if (gameDetails == null)
            throw new ArgumentException("game details is not found");
        return gameDetails;
    }

    public async Task<List<GameStoreDTO>?> GetGamesBySectionWithFiltrationAsync(GamesBySectionFiltrations filter, int? UserId)
    {
        List<GameStoreDTO>? games = await _gamesData.GetGamesBySectionWithFiltrationAsync(filter, UserId);
        if (games == null)
            throw new ArgumentException("games in this section are not found");
        return games;
    }

    public async Task<FiltrationDataOfGamesBySection?> GetGamesBySectionFiltrations(UserStoreSectionType sectionType, int? UserId)
    {
        FiltrationDataOfGamesBySection? filtration = await _gamesData.GetGamesBySectionFiltrations(sectionType, UserId);
        if (filtration == null)
            throw new ArgumentException("filtration of games by section are not found");
        return filtration;
    }

}

