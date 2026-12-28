using System.Security.Claims;
using Business_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GameZoneBack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentMethodsController : ControllerBase
    {
        private readonly IPaymentMethodsService _paymentMethodsService;

        public PaymentMethodsController(IPaymentMethodsService paymentMethodsService)
        {
            _paymentMethodsService = paymentMethodsService;
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Authorize(Roles = "Customer,Admin")]
        // we will implement it fo the admin later to get the users cards by id
        public async Task<IActionResult> GetUserCards()
        {

            string? role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (role == "Admin")
                throw new NotImplementedException("admin layout is not implemented yet");

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int currentUserId))
                return Unauthorized();

            var data = await _paymentMethodsService.GetUserCardsAsync(currentUserId);
            if (data == null)
                return NotFound("User not found.");
            //cards can be empty (user don't have any card)
            return Ok(data);
        }


        [HttpPut("default-card")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> ChangeDefaultCard(int cardId)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int currentUserId))
                return Unauthorized();

            bool? result = await _paymentMethodsService
                .ChangeDefaultCardAsync(cardId, currentUserId);

            if (result == null)
                return NotFound("User or card not found.");

            if (result == false)
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Default card was not changed.");

            return Ok(new
            {
                message = "Default card changed successfully."
            });
        }


    }
}
