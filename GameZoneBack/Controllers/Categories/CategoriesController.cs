using Business_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GameZoneBack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoriesService _categoriesService;

        // We inject the business service instead of creating it with `new`.
        // This keeps the controller independent from the concrete implementation
        // and allows us to replace the service with a mock/fake during unit tests.
        public CategoriesController(ICategoriesService categoriesService)
        {
            _categoriesService = categoriesService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [AllowAnonymous]
        public async Task<IActionResult> GetCategoriesAsync()
        {
            var data = await _categoriesService.GetCategoriesAsync();
            if (data!.Count == 0)
                return BadRequest("categories Not found");
            return Ok(data);
        }
    }
}
