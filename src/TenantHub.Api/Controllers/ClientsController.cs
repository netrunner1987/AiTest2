using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TenantHub.Api.Services;
using TenantHub.Contracts;

namespace TenantHub.Api.Controllers;

[ApiController]
[Authorize(Roles = AppRoles.TenantUsers)]
[Route("api/clients")]
public sealed class ClientsController(ClientService clients) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ClientListItem>>> List(CancellationToken cancellationToken) =>
        Ok(await clients.ListAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ClientDetail>> Get(Guid id, CancellationToken cancellationToken) =>
        Ok(await clients.GetAsync(id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<ClientDetail>> Create(SaveClientRequest request, CancellationToken cancellationToken)
    {
        var created = await clients.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ClientDetail>> Update(Guid id, SaveClientRequest request, CancellationToken cancellationToken) =>
        Ok(await clients.UpdateAsync(id, request, cancellationToken));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await clients.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPost("{clientId:guid}/jobs")]
    public async Task<ActionResult<JobDto>> CreateJob(Guid clientId, SaveJobRequest request, CancellationToken cancellationToken)
    {
        var created = await clients.CreateJobAsync(clientId, request, cancellationToken);
        return Created($"/api/jobs/{created.Id}", created);
    }

    [HttpGet("/api/jobs")]
    public async Task<ActionResult<IReadOnlyList<JobDto>>> ListJobs(
        [FromQuery] string? q,
        [FromQuery] string? industry,
        [FromQuery] string? status,
        [FromQuery] Guid? clientId,
        CancellationToken cancellationToken) =>
        Ok(await clients.ListJobsAsync(q, industry, status, clientId, cancellationToken));

    [HttpGet("/api/jobs/{id:guid}")]
    public async Task<ActionResult<JobDto>> GetJob(Guid id, CancellationToken cancellationToken) =>
        Ok(await clients.GetJobAsync(id, cancellationToken));

    [HttpPut("/api/jobs/{id:guid}")]
    public async Task<ActionResult<JobDto>> UpdateJob(Guid id, SaveJobRequest request, CancellationToken cancellationToken) =>
        Ok(await clients.UpdateJobAsync(id, request, cancellationToken));

    [HttpDelete("/api/jobs/{id:guid}")]
    public async Task<IActionResult> DeleteJob(Guid id, CancellationToken cancellationToken)
    {
        await clients.DeleteJobAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPut("/api/jobs/{id:guid}/contacts")]
    public async Task<ActionResult<JobDto>> AssignContacts(
        Guid id,
        AssignJobContactsRequest request,
        CancellationToken cancellationToken) =>
        Ok(await clients.AssignContactsAsync(id, request, cancellationToken));

    [HttpPost("{clientId:guid}/contacts")]
    public async Task<ActionResult<OrganizationPersonDto>> CreateContact(
        Guid clientId,
        SaveOrganizationPersonRequest request,
        CancellationToken cancellationToken)
    {
        var created = await clients.CreateContactAsync(clientId, request, cancellationToken);
        return Created($"/api/client-contacts/{created.Id}", created);
    }

    [HttpGet("/api/client-contacts/{id:guid}")]
    public async Task<ActionResult<OrganizationPersonDto>> GetContact(Guid id, CancellationToken cancellationToken) =>
        Ok(await clients.GetContactAsync(id, cancellationToken));

    [HttpPut("/api/client-contacts/{id:guid}")]
    public async Task<ActionResult<OrganizationPersonDto>> UpdateContact(
        Guid id,
        SaveOrganizationPersonRequest request,
        CancellationToken cancellationToken) =>
        Ok(await clients.UpdateContactAsync(id, request, cancellationToken));

    [HttpDelete("/api/client-contacts/{id:guid}")]
    public async Task<IActionResult> DeleteContact(Guid id, CancellationToken cancellationToken)
    {
        await clients.DeleteContactAsync(id, cancellationToken);
        return NoContent();
    }
}
