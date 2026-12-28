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
    public class FriendsController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IFriendRequestsService _friendRequestsService;

        public FriendsController(IUserService userService, IFriendRequestsService friendRequestsService)
        {
            _userService = userService;
            _friendRequestsService = friendRequestsService;
        }

        [HttpGet("requests")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetFriendRequests(int pageSize, int pageNumber)
        {
            int? currentUserId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var checkForUser = await _userService.CheckIfUserExist(currentUserId ?? -1);
            if (checkForUser == false)
                return NotFound("not found a user with this id");

            var Data = await _friendRequestsService.GetFriendRequestsAsync(currentUserId ?? -1, pageSize, pageNumber);
            if (Data == null)
                return BadRequest("Friend requests are not found");
            return Ok(Data);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> PerformActionOnFriendRequest([FromBody] PerformActionOnFriendRequestDTO dto)
        {
            int? currentUserId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var checkForUser = await _userService.CheckIfUserExist(currentUserId ?? -1);
            if (checkForUser == false)
                return NotFound("not found a user with this id");

            var Data = await _friendRequestsService.PerformActionOnFriendRequest(currentUserId ?? -1, dto);
            if (Data == null)
                return BadRequest("can not perform action on friend request");
            return Ok(Data);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Customer")]
        // maybe later the admin can access this api to see the all the friends of a user
        public async Task<IActionResult> GetFriends([FromQuery] GetFriendsRequest request)
        {
            int? currentUserId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var checkForUser = await _userService.CheckIfUserExist(currentUserId ?? -1);
            if (checkForUser == false)
                return NotFound("not found a user with this id");

            var Data = await _friendRequestsService.GetFriendAsync(currentUserId ?? -1, request);
            if (Data == null)
                return BadRequest("not found friends");
            return Ok(Data);
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> DeleteFriendById(int friendRequestId)
        {
            int? currentUserId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var checkForUser = await _userService.CheckIfUserExist(currentUserId ?? -1);
            if (checkForUser == false)
                return NotFound("not found a user with this id");

            var checkForFriend = await _friendRequestsService.CheckIfExistFriend(friendRequestId);
            if (!checkForFriend)
                return NotFound("not found a freindship with this id");
            var Data = await _friendRequestsService.DeleteFriendAsync(friendRequestId);
            if (!Data)
                return BadRequest("friend is not removed");
            return Ok(Data);
        }

        [HttpGet("blocked")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Customer")]
        // maybe later the admin can access this api to see the blocked friends of a user
        public async Task<IActionResult> GetBlockedFriends([FromQuery] GetFriendsRequest request)
        {
            int? currentUserId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var checkForUser = await _userService.CheckIfUserExist(currentUserId ?? -1);
            if (checkForUser == false)
                return NotFound("not found a user with this id");

            var Data = await _friendRequestsService.GetBlockedFriendsAsync(currentUserId ?? -1, request);
            if (Data == null)
                return BadRequest("not found blocked friends");
            return Ok(Data);
        }

        [HttpGet("search")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Customer,Admin")]
        public async Task<IActionResult> GetUsers([FromQuery] GetUsersRequest request)
        {
            string? role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (role == "Admin")
                throw new NotImplementedException("admin layout is not implemented yet");

            int? currentUserId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var checkForUser = await _userService.CheckIfUserExist(currentUserId ?? -1);
            if (checkForUser == false)
                return NotFound("not found a user with this id");

            var Data = await _friendRequestsService.GetUsersAsync(currentUserId ?? -1, request);
            if (Data == null)
                return BadRequest("not found blocked friends");
            return Ok(Data);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> SendFriendRequest(int userId)
        {
            int? currentUserId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var checkForUser = await _userService.CheckIfUserExist(userId);
            if (checkForUser == false)
                return NotFound("not found a user with this id");

            var checkForFriend = await _friendRequestsService.
                CheckIfExistFriendship(currentUserId ?? -1, userId);
            if (!checkForFriend)
            {
                var res = await _friendRequestsService.
                CreateNewFrienshipAsync(currentUserId ?? -1, userId);
                if (!res)
                {
                    return BadRequest("Request is not sended");
                }
                return Ok(res);
            }
            else
            {
                var res = await _friendRequestsService.
                    UpdateStateFromRejectedToPending(currentUserId ?? -1, userId);
                if (!res)
                {
                    return BadRequest("Request is not sended");
                }
                return Ok(res);
            }
        }

        [HttpGet("{Id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetUserFriends([FromQuery] GetUsersRequest request, int Id)
        {
            int? currentUserId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            if (Id == currentUserId)
                return BadRequest("this api can't be called for the user it self");
            var checkForUser = await _userService.CheckIfUserExist(Id);
            if (checkForUser == false)
                return NotFound("not found a user with this id");

            var Data = await _friendRequestsService.GetUserFriendsAsync(Id, request, currentUserId);
            if (Data == null)
                return BadRequest("not found user friends");
            return Ok(Data);
        }
    }
}
