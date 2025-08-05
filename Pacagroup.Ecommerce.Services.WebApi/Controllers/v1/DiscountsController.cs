using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Application.Interface.UseCases;
using Pacagroup.Ecommerce.Transversal.Common;
using Swashbuckle.AspNetCore.Annotations;

namespace Pacagroup.Ecommerce.Services.WebApi.Controllers.v1
{
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [SwaggerTag("Discounts Management")]
    [ApiVersion("1.0")]
    public class DiscountsController : ControllerBase
    {
        private readonly IDiscountsApplication _discountsApplication;

        public DiscountsController(IDiscountsApplication discountsApplication)
        {
            _discountsApplication = discountsApplication;
        }

        [HttpPost("Create")]
        [SwaggerOperation(Summary = "Create a new discount", Description = "Creates a new discount in the system.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Discount created successfully", typeof(Response<bool>))]
        public async Task<IActionResult> Create([FromBody] DiscountDTO discountDTO)
        {
            if (discountDTO == null)
                return BadRequest();

            var response = await _discountsApplication.Create(discountDTO);

            if (response.IsSuccess)
                return Ok(response);

            return BadRequest(response);
        }

        [HttpPut("Update/{id}")]
        [SwaggerOperation(Summary = "Update an existing discount", Description = "Updates an existing discount in the system.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Discount updated successfully", typeof(Response<bool>))]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] DiscountDTO discountDTO)
        {
            var discountDTOExisting = await _discountsApplication.Get(id);

            if (discountDTOExisting == null)
                return NotFound(discountDTOExisting);

            if (discountDTO == null)
                return BadRequest();

            var response = await _discountsApplication.Update(discountDTO);

            if (response.IsSuccess)
                return Ok(response);

            return BadRequest(response);
        }

        [HttpDelete("Delete/{id}")]
        [SwaggerOperation(Summary = "Delete a discount", Description = "Deletes a discount from the system.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Discount deleted successfully", typeof(Response<bool>))]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var response = await _discountsApplication.Delete(id);

            if (response.IsSuccess)
                return Ok(response);

            return BadRequest(response);
        }

        [HttpGet("Get/{id}")]
        [SwaggerOperation(Summary = "Get a discount by ID", Description = "Retrieves a discount by its ID from the system.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Discount retrieved successfully", typeof(Response<DiscountDTO>))]
        public async Task<IActionResult> Get([FromRoute] int id)
        {
            var response = await _discountsApplication.Get(id);

            if (response.IsSuccess)
                return Ok(response);

            return BadRequest(response);
        }

        [HttpGet("GetAll")]
        [SwaggerOperation(Summary = "Get all discounts", Description = "Retrieves all discounts from the system.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Discounts retrieved successfully", typeof(Response<IEnumerable<DiscountDTO>>))]
        public async Task<IActionResult> GetAll()
        {
            var response = await _discountsApplication.GetAll();

            if (response.IsSuccess)
                return Ok(response);

            return BadRequest(response);
        }
    }
}
