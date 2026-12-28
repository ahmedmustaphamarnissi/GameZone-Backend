using System.Security.Claims;
using Business_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.DTO;
using static System.Net.WebRequestMethods;

namespace GameZoneBack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;
        private readonly IGamesService _gamesService;
        private readonly IUserService _userService;
        private readonly IPurshasedGamesService _purchasedGamesService;

        public WishlistController(
            IWishlistService wishlistService,
            IGamesService gamesService,
            IUserService userService,
            IPurshasedGamesService purchasedGamesService)
        {
            _wishlistService = wishlistService;
            _gamesService = gamesService;
            _userService = userService;
            _purchasedGamesService = purchasedGamesService;
        }

        [HttpPost("Add")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> AddGameToWishlist(int gameId, int userId)
        {

            var checkForGame = await _gamesService.CheckIfGameExist(gameId);
            if (checkForGame == false)
                return NotFound("not found a game with this id");
            var checkForUser = await _userService.CheckIfUserExist(userId);
            if (checkForUser == false)
                return NotFound("not found a user with this id");
            int? currentUserId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            if (currentUserId != userId)
                return StatusCode(StatusCodes.Status403Forbidden, "You can't control another user's account wishlist.");

            var IsGamePurshased = await _purchasedGamesService.IsGamePurshased(gameId, userId);

            if (IsGamePurshased == false)
            {

                var CheckIfGameInWishlist = await _wishlistService.IsGameInWishList(gameId, userId);
                if (CheckIfGameInWishlist == false)
                {
                    var res = await _wishlistService.AddGameToWishList(gameId, userId);
                    if (res == false)
                        return BadRequest("this game is not added to the wishlist");
                    return Ok();
                }
                else
                {
                    return BadRequest("this game is already in the wishlist");
                }
            }
            else
            {
                return BadRequest("this game is already purshased");
            }
        }

        [HttpDelete("Remove")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> RemoveGameFromWishlist(int gameId, int userId)
        {

            var checkForGame = await _gamesService.CheckIfGameExist(gameId);
            if (checkForGame == false)
                return NotFound("not found a game with this id");
            var checkForUser = await _userService.CheckIfUserExist(userId);
            if (checkForUser == false)
                return NotFound("not found a user with this id");
            int? currentUserId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            if (currentUserId != userId)
                return StatusCode(StatusCodes.Status403Forbidden, "You can't control another user's account wishlist.");

            var CheckIfGameInWishlist = await _wishlistService.IsGameInWishList(gameId, userId);
            if (CheckIfGameInWishlist == true)
            {
                var res = await _wishlistService.RemoveGameFromWishList(gameId, userId);
                if (res == false)
                    return BadRequest("this game is not removed from the wishlist");
                return Ok();
            }
            else
            {
                return BadRequest("this game is not in the wishlist");
            }
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Customer")]
        // maybe the admin cann access this page later to see the wishlist of the user
        public async Task<IActionResult> GetWishListGames([FromQuery] WishListRequest request)
        {
            int? currentUserId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var checkForUser = await _userService.CheckIfUserExist(currentUserId ?? -1);
            if (checkForUser == false)
                return NotFound("not found a user with this id");

            var Data = await _wishlistService.GetWishListGamesAsync(request, currentUserId);
            if (Data == null)
                return BadRequest("Wishlist is not found");
            return Ok(Data);
        }

        [HttpGet("search")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetWishListGamesBySearch([FromQuery] WishListBySearchRequest request)

        {
            if (request.pageNumber <= 0 || request.pageSize <= 0)
                return BadRequest("page size and page number must be > 0");

            int? currentUserId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var checkForUser = await _userService.CheckIfUserExist(currentUserId ?? -1);
            if (checkForUser == false)
                return NotFound("not found a user with this id");

            var Data = await _wishlistService.GetWishListGamesBySearchAsync(request, currentUserId);
            if (Data == null)
                return BadRequest("Wishlist games with this search text are not found");
            return Ok(Data);
        }
    }
}
