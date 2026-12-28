using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access_Layer;
using GameZoneBack.Models;
using Microsoft.Extensions.Configuration;
using Models.DTO;
using Models.DTO.Filter;

namespace Business_Layer
{
    public class clsWishlist : IWishlistService
    {
        private readonly IWishlistData _wishlistData;

        public clsWishlist(IWishlistData wishlistData)
        {
            _wishlistData = wishlistData;
        }

        public async Task<bool> IsGameInWishList(int GameId, int UserId)
        {
            return await _wishlistData.IsGameInWishList(GameId, UserId);
        }

        public async Task<bool> AddGameToWishList(int GameId, int UserId)
        {
            return await _wishlistData.AddGameToWishList(GameId, UserId);
        }

        public async Task<bool> RemoveGameFromWishList(int GameId, int UserId)
        {
            return await _wishlistData.RemoveGameFromWishList(GameId, UserId);
        }

        public async Task<FiltrationDataOfGamesBySection> GetWishListGamesFiltrations(int? UserId)
        {
            var Data = await _wishlistData.GetWishListGamesFiltrations(UserId);
            if (Data == null)
                throw new ArgumentException("Wish list filtrations not found");

            return Data;
        }

        public async Task<List<generalGameDTO>?> GetWishListGamesAsync(WishListRequest filter, int? UserId)
        {
            var Data = await _wishlistData.GetWishListGamesAsync(filter, UserId);
            if (Data == null)
                throw new ArgumentException("Wishlist is not found");

            return Data;
        }

        public async Task<WishListGamesDTO?> GetWishListGamesBySearchAsync(WishListBySearchRequest request, int? UserId)
        {
            var Data = await _wishlistData.GetWishListGamesBySearchAsync(request, UserId);
            if (Data == null)
                throw new ArgumentException("Wishlist games with this search text are not found");

            return Data;
        }
    }
}
