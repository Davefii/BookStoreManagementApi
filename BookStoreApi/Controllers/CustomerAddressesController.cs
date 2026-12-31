using ApplicationLayer.DTOs.CustomerAddresses;
using ApplicationLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/v1/customers/{customerId:int}/addresses")]
public class CustomerAddressesController(ICustomerAddressService addresses) : ControllerBase
{
    [HttpGet ("GetAllCustomerAddresses", Name = "GetAllCustomerAddresses")]
    public async Task<ActionResult<List<CustomerAddressDto>>> GetAll(int customerId, CancellationToken ct)
        => Ok(await addresses.GetAllAsync(customerId, ct));

    [HttpGet("GetCustomerAddressBy{id:int}", Name = "GetCustomerAddressByID")]
    public async Task<ActionResult<CustomerAddressDto>> GetById(int customerId, int id, CancellationToken ct)
        => Ok(await addresses.GetByIdAsync(customerId, id, ct));

    [HttpPost ("AddCustomerAddress", Name = "AddCustomerAddress")]
    public async Task<ActionResult<CustomerAddressDto>> Create(
        int customerId, SaveCustomerAddressRequest request, CancellationToken ct)
    {
        var created = await addresses.CreateAsync(customerId, request, ct);
        return CreatedAtAction(nameof(GetById), new { customerId, id = created.Id }, created);
    }

    [HttpPut("UpdateCustomerAddressByID{id:int}", Name = "UpdateCustomerAddressByID")]
    public async Task<ActionResult<CustomerAddressDto>> Update(
        int customerId, int id, SaveCustomerAddressRequest request, CancellationToken ct)
        => Ok(await addresses.UpdateAsync(customerId, id, request, ct));

    [HttpPut("SetCustomerAddress{id:int}/default", Name = "SetCustomerAddressBy")]
    public async Task<IActionResult> SetDefault(int customerId, int id, CancellationToken ct)
    {
        await addresses.SetDefaultAsync(customerId, id, ct);
        return NoContent();
    }

    [HttpDelete("DeleteCustomerAddressByID{id:int}", Name = "DeleteCustomerAddressByID")]
    public async Task<IActionResult> Delete(int customerId, int id, CancellationToken ct)
    {
        await addresses.DeleteAsync(customerId, id, ct);
        return NoContent();
    }
}