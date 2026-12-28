using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access_Layer;
using GameZoneBack.Models;
using Microsoft.Extensions.Configuration;
using Models.Data.enums;
using Models.DTO;

namespace Business_Layer;

public class clsPurshasedGames : IPurshasedGamesService
{
    private readonly IPurshasedGamesData _purshasedGamesData;
    private readonly IGamesData _gamesData;
    private readonly INotificationsData _notificationsData;

    public clsPurshasedGames(
        IPurshasedGamesData purshasedGamesData,
        IGamesData gamesData,
        INotificationsData notificationsData)
    {
        _purshasedGamesData = purshasedGamesData;
        _gamesData = gamesData;
        _notificationsData = notificationsData;
    }

    public async Task<bool> IsGamePurshased(int GameId, int UserId)
    {
        return await _purshasedGamesData.IsGamePurshased(GameId, UserId);
    }
    public async Task<List<LibraryGameItemDTO>?> GetPurchasedGames(int? userId)
    {
        var Data = await _purshasedGamesData.GetPurchasedGames(userId);
        if (Data == null)
            throw new ArgumentException("Purchased games not found");
        return Data;
    }
    public async Task<GameInLibraryDetails?> GetPurchasedGameDetailsAsync(int gameId, int? userId)
    {
        var Data = await _purshasedGamesData.GetPurchasedGameDetails(gameId, userId);
        if (Data == null)
            throw new ArgumentException("Purchased game details not found");
        return Data;
    }
    public async Task<PurshasedHistoryDTO?> GetPurshasedHistoryAsync(PurshasedHistoryRequest request, int? userId)
    {
        var Data = await _purshasedGamesData.GetPurshasedHistoryAsync(request, userId);
        if (Data == null)
            throw new ArgumentException("Purchased games history is not found");
        return Data;
    }

    public async Task<bool> PerformActionOnFavoriteGame(int userId, int GameId, bool IsToFavorite)
    {
        return await _purshasedGamesData.PerformActionOnFavoriteGame(userId, GameId, IsToFavorite);
    }

    public async Task<bool?> PurchaseAGameAsync(int userId, int GameId, int paymentId, bool isGift = false)
    {
        var res = await _purshasedGamesData.PurchaseAGameAsync(userId, GameId, paymentId);
        if (res == true)
        {
            string? gameName = await _gamesData.GetGameNameAsync(GameId);

            if (isGift)
            {
                await _notificationsData
                    .NotificateUserAsync(userId, enNotificationType.GameGift, gameName ?? "game");
            }
            else
            {
                await _notificationsData
                    .NotificateUserAsync(userId, enNotificationType.PurchaseSuccessful, gameName ?? "game");
            }
        }
        return res;
    }
    public async Task<PurchaseCredentials?> GetUserPurchaseCredentials(int userId, int gameId)
    {
        return await _purshasedGamesData.GetUserPurchaseCredentials(userId, gameId);
    }
}
