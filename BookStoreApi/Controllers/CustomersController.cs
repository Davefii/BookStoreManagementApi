using ApplicationLayer.DTOs.Common;
using ApplicationLayer.DTOs.Customers;
using ApplicationLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class CustomersController(ICustomerService customers) : ControllerBase
    {
        [HttpGet ("GetAllCustomers", Name = "GetAllCustomers")]
        public async Task<ActionResult<PagedResult<CustomerDto>>> GetAll(
            [FromQuery] CustomerQuery query, CancellationToken ct)
            => Ok(await customers.GetAllAsync(query, ct));

        [HttpGet("GetCustomerByID{id:int}")]
        public async Task<ActionResult<CustomerDto>> GetById(int id, CancellationToken ct)
            => Ok(await customers.GetByIdAsync(id, ct));

        [HttpPut("UpdateCustomerByID{id:int}")]
        public async Task<ActionResult<CustomerDto>> Update(
            int id, UpdateCustomerRequest request, CancellationToken ct)
            => Ok(await customers.UpdateAsync(id, request, ct));
    }
}