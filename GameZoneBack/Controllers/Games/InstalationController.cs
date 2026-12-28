using System.Security.Claims;
using Business_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.DTO;

namespace GameZoneBack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InstalationController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IInstalationGamesService _installationService;
        private readonly IPurshasedGamesService _purchasedGamesService;

        public InstalationController(
            IUserService userService,
            IInstalationGamesService installationService,
            IPurshasedGamesService purchasedGamesService)
        {
            _userService = userService;
            _installationService = installationService;
            _purchasedGamesService = purchasedGamesService;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> CreateNewInstalationColumn([FromBody] PostInstalationGameDTO postInstalationGameDTO)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int currentUserId))
                return Unauthorized();

            var checkForUser = await _userService.CheckIfUserExist(currentUserId);
            if (!checkForUser)
                return NotFound("User not found.");

            var checkIfGameIsPurchased =
                await _purchasedGamesService.IsGamePurshased(postInstalationGameDTO.gameId, currentUserId);

            if (!checkIfGameIsPurchased)
                return BadRequest("Game not purchased.");

            var data = await _installationService.CreateNewInstalationColumn(postInstalationGameDTO, currentUserId);

            if (data == null)
                return BadRequest("Error creating installation.");

            return Ok(data);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> UpdateGameInstallation([FromBody] UpdateInstalationGameDTO request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int currentUserId))
                return Unauthorized();

            var checkForUser = await _userService.CheckIfUserExist(currentUserId);
            if (!checkForUser)
                return NotFound("User not found.");

            var checkIfInstallationExists =
                await _installationService.CheckIfInstallationGameExist(request.InstallationId, currentUserId);

            if (!checkIfInstallationExists)
                return NotFound("Installation not found.");

            var updated = await _installationService.UpdateInstalationGame(request);

            if (!updated)
                return BadRequest("Error updating installation.");

            return Ok(updated);
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> DeleteGameInstallation(int InstallationGameId)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int currentUserId))
                return Unauthorized();

            var checkForUser = await _userService.CheckIfUserExist(currentUserId);
            if (!checkForUser)
                return NotFound("User not found.");

            var checkIfInstallationExists =
                await _installationService.CheckIfInstallationGameExist(InstallationGameId, currentUserId);

            if (!checkIfInstallationExists)
                return NotFound("Installation not found.");

            var deleted = await _installationService.DeleteInstallationGame(InstallationGameId);

            if (!deleted)
                return BadRequest("Error deleting installation.");

            return Ok(deleted);
        }
    }
}
