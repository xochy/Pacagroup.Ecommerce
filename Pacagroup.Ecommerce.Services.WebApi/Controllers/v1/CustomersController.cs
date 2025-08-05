using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pacagroup.Ecommerce.Application.DTO;
using Pacagroup.Ecommerce.Application.Interface.UseCases;
using Pacagroup.Ecommerce.Transversal.Common;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;
using System.Runtime.CompilerServices;

namespace Pacagroup.Ecommerce.Services.WebApi.Controllers.v1
{
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [SwaggerTag("Customers Management")]
    [ApiVersion("1.0")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomersApplication _customersApplication;

        public CustomersController(ICustomersApplication customersApplication)
        {
            _customersApplication = customersApplication;
        }

        [HttpPost("InsertAsync")]
        [SwaggerOperation(Summary = "Insert a new customer", Description = "Inserts a new customer into the system.")]
        [SwaggerResponse((int)HttpStatusCode.OK, "Customer inserted successfully", typeof(Response<bool>))]
        public async Task<IActionResult> InsertAsync([FromBody] CustomerDTO customerDTO)
        {
            if (customerDTO == null)
                return BadRequest();

            var response = await _customersApplication.InsertAsync(customerDTO);

            if (response.IsSuccess)
                return Ok(response);

            return StatusCode((int)HttpStatusCode.InternalServerError, response);
        }

        [HttpPut("UpdateAsync/{customerId}")]
        [SwaggerOperation(Summary = "Update an existing customer", Description = "Updates an existing customer in the system.")]
        [SwaggerResponse((int)HttpStatusCode.OK, "Customer updated successfully", typeof(Response<bool>))]
        public async Task<IActionResult> UpdateAsync([FromRoute] string customerId, [FromBody] CustomerDTO customerDTO)
        {
            if (customerDTO == null)
                return BadRequest();

            if (!customerId.Equals(customerDTO.CustomerId))
                return BadRequest();

            var response = await _customersApplication.UpdateAsync(customerDTO);

            if (response.IsSuccess)
                return Ok(response);

            return StatusCode((int)HttpStatusCode.InternalServerError, response);
        }

        [HttpDelete("DeleteAsync/{customerId}")]
        [SwaggerOperation(Summary = "Delete a customer", Description = "Deletes a customer from the system.")]
        [SwaggerResponse((int)HttpStatusCode.OK, "Customer deleted successfully", typeof(Response<bool>))]
        public async Task<IActionResult> DeleteAsync([FromRoute] string customerId)
        {
            if (string.IsNullOrEmpty(customerId))
                return BadRequest();

            var response = await _customersApplication.DeleteAsync(customerId);

            if (response.IsSuccess)
                return Ok(response);

            return StatusCode((int)HttpStatusCode.InternalServerError, response);
        }

        [HttpGet("GetAsync/{customerId}")]
        [SwaggerOperation(Summary = "Get a customer by ID", Description = "Retrieves a customer from the system by their ID.")]
        [SwaggerResponse((int)HttpStatusCode.OK, "Customer retrieved successfully", typeof(Response<CustomerDTO>))]
        public async Task<IActionResult> GetAsync([FromRoute] string customerId)
        {
            if (string.IsNullOrEmpty(customerId))
                return BadRequest();

            var response = await _customersApplication.GetAsync(customerId);

            if (response.IsSuccess)
                return Ok(response);

            return BadRequest(response);
        }

        [HttpGet("GetAllAsync")]
        [SwaggerOperation(Summary = "Get all customers", Description = "Retrieves all customers from the system.")]
        [SwaggerResponse((int)HttpStatusCode.OK, "Customers retrieved successfully", typeof(Response<IEnumerable<CustomerDTO>>))]
        public async Task<IActionResult> GetAllAsync()
        {
            var response = await _customersApplication.GetAllAsync();

            if (response.IsSuccess)
                return Ok(response);

            return BadRequest(response);
        }

        [HttpGet("GetAllWithPaginationAsync")]
        [SwaggerOperation(Summary = "Get all customers with pagination", Description = "Retrieves all customers from the system with pagination support.")]
        [SwaggerResponse((int)HttpStatusCode.OK, "Customers retrieved successfully with pagination", typeof(ResponsePagination<IEnumerable<CustomerDTO>>))]
        public async Task<IActionResult> GetAllWithPaginationAsync([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            if (pageNumber <= 0 || pageSize <= 0)
                return BadRequest("Page and PageSize must be greater than zero.");

            var response = await _customersApplication.GetAllWithPaginationAsync(pageNumber, pageSize);

            if (response.IsSuccess)
                return Ok(response);

            return BadRequest(response);
        }
    }
}
