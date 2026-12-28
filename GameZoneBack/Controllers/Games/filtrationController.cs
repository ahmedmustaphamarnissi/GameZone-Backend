using System.Security.Claims;
using Business_Layer;
using Data_Access_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.Data.enums;
using static System.Net.WebRequestMethods;

namespace GameZoneBack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class filtrationController : ControllerBase
    {
        private readonly ICategoriesService _categoriesService;
        private readonly IGamesService _gamesService;
        private readonly ICompaniesService _companiesService;
        private readonly IUserService _userService;
        private readonly IWishlistService _wishlistService;

        public filtrationController(
            ICategoriesService categoriesService,
            IGamesService gamesService,
            ICompaniesService companiesService,
            IUserService userService,
            IWishlistService wishlistService)
        {
            _categoriesService = categoriesService;
            _gamesService = gamesService;
            _companiesService = companiesService;
            _userService = userService;
            _wishlistService = wishlistService;
        }

        [HttpGet("category/{Id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AllowAnonymous]
        public async Task<IActionResult> GetGamesByCategoryFiltrations(int Id)
        {
            if (Id <= 0)
                return BadRequest("Id must be valid");
            var check = await _categoriesService.CheckIfCategorieExist(Id);
            if (check == false)
                return NotFound("not found a categorie with this id");

            var data = await _gamesService.GetGamesByCategoryFiltrations(Id);
            return Ok(data);
        }


        [HttpGet("publisher/{Id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AllowAnonymous]
        public async Task<IActionResult> GetGamesByPublisherFiltrations(int Id)
        {
            if (Id <= 0)
                return BadRequest("Id must be valid");
            var check = await _companiesService.CheckIfCompanyExist(Id);
            if (check == false)
                return NotFound("not found a publisher with this id");

            var data = await _gamesService.GetGamesByPublisherFiltrations(Id);
            return Ok(data);
        }

        [HttpGet("user/section")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetGamesBySectionFiltrations(UserStoreSectionType SectionType)
        {
            int? userId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var data = await _gamesService.GetGamesBySectionFiltrations(SectionType, userId);
            return Ok(data);
        }

        [HttpGet("user/wishlist")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetWishlistGamesFiltrations()
        {


            int? currentUserId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var checkForUser = await _userService.CheckIfUserExist(currentUserId ?? 0);
            if (checkForUser == false)
                return NotFound("not found a user with this id");

            var data = await _wishlistService.GetWishListGamesFiltrations(currentUserId);
            return Ok(data);
        }
    }
}
