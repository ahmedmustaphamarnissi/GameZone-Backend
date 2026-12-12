using System.Security.Claims;
using Data_Access_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.DTO;

namespace GameZoneBack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IFileStorageService _fileStorage;

        public NotificationsController(IConfiguration config, IFileStorageService fileStorage)
        {
            _config = config;
            _fileStorage = fileStorage;
        }

        [HttpPut("read")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> ReadUserNotifications()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int currentUserId))
                return Unauthorized();

            bool? anser = await new Business_Layer.clsNotifications(_config, _fileStorage).ReadUserNotificationsAsync(currentUserId);
            if (anser == null)
                return NotFound("user is not found");
            return Ok(new { message = "notifications are read successfully" });
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetUserNotificationsAsync
        (int pageNumber, int pageSize = 8)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int currentUserId))
                return Unauthorized();

            if (pageNumber <= 0 || pageSize <= 0)
                return BadRequest("pageNumber and pageSize must be greater than 0");

            var notifications = await new Business_Layer.clsNotifications(_config, _fileStorage).
                GetUserNotificationsAsync(currentUserId, pageNumber, pageSize);
            if (notifications == null)
                return NotFound("user is not found");

            return Ok(notifications);
        }
    }
}
