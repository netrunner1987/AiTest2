using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TenantHub.Api.Services;
using TenantHub.Contracts;

namespace TenantHub.Api.Controllers;

[ApiController]
[Authorize(Roles = AppRoles.TenantUsers)]
[Route("api/vendors")]
public sealed class VendorsController(VendorService vendors) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<VendorListItem>>> List(CancellationToken cancellationToken) =>
        Ok(await vendors.ListAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<VendorDetail>> Get(Guid id, CancellationToken cancellationToken) =>
        Ok(await vendors.GetAsync(id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<VendorDetail>> Create(SaveVendorRequest request, CancellationToken cancellationToken)
    {
        var created = await vendors.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<VendorDetail>> Update(Guid id, SaveVendorRequest request, CancellationToken cancellationToken) =>
        Ok(await vendors.UpdateAsync(id, request, cancellationToken));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await vendors.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPost("{vendorId:guid}/staff")]
    public async Task<ActionResult<OrganizationPersonDto>> CreateStaff(
        Guid vendorId,
        SaveVendorStaffRequest request,
        CancellationToken cancellationToken)
    {
        var created = await vendors.CreateStaffAsync(vendorId, request, cancellationToken);
        return Created($"/api/vendor-staff/{created.Id}", created);
    }

    [HttpGet("/api/vendor-staff/{id:guid}")]
    public async Task<ActionResult<OrganizationPersonDto>> GetStaff(Guid id, CancellationToken cancellationToken) =>
        Ok(await vendors.GetStaffAsync(id, cancellationToken));

    [HttpPut("/api/vendor-staff/{id:guid}")]
    public async Task<ActionResult<OrganizationPersonDto>> UpdateStaff(
        Guid id,
        SaveOrganizationPersonRequest request,
        CancellationToken cancellationToken) =>
        Ok(await vendors.UpdateStaffAsync(id, request, cancellationToken));

    [HttpDelete("/api/vendor-staff/{id:guid}")]
    public async Task<IActionResult> DeleteStaff(Guid id, CancellationToken cancellationToken)
    {
        await vendors.DeleteStaffAsync(id, cancellationToken);
        return NoContent();
    }
}
