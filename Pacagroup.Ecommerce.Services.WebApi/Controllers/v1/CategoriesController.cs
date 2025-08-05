using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Application.Interface.UseCases;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;

namespace Pacagroup.Ecommerce.Services.WebApi.Controllers.v1
{
    [Authorize]
    [EnableRateLimiting("fixedWindow")]
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [SwaggerTag("Categories Management")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoriesApplication _categoriesApplication;

        public CategoriesController(ICategoriesApplication categoriesApplication)
        {
            _categoriesApplication = categoriesApplication;
        }

        [HttpGet("GetAllAsync")]
        [SwaggerOperation(Summary = "Get all categories", Description = "Retrieves all categories from the system.")]
        [SwaggerResponse((int)HttpStatusCode.OK, "Categories retrieved successfully", typeof(IEnumerable<CategoryDTO>))]
        public async Task<IActionResult> GetAllAsync()
        {
            var response = await _categoriesApplication.GetAllAsync();

            if (response.IsSuccess)
                return Ok(response);

            return BadRequest(response.Message);

        }
    }
}
