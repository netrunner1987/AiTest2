using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using TenantHub.Contracts;
using TenantHub.Web.Security;

namespace TenantHub.Web.Api;

public sealed class TenantApiClient(HttpClient http, ApiTokenStore tokens)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken) =>
        SendAsync<LoginResponse>(() => http.PostAsJsonAsync("api/auth/login", request, Json, cancellationToken), cancellationToken);

    public Task<IReadOnlyList<TenantListItem>> GetTenantsAsync(CancellationToken cancellationToken) =>
        SendAsync<IReadOnlyList<TenantListItem>>(() => http.GetAsync("api/tenants", cancellationToken), cancellationToken);

    public Task<TenantDetail> GetTenantAsync(Guid id, CancellationToken cancellationToken) =>
        SendAsync<TenantDetail>(() => http.GetAsync($"api/tenants/{id}", cancellationToken), cancellationToken);

    public Task<TenantDetail> CreateTenantAsync(CreateTenantRequest request, CancellationToken cancellationToken) =>
        SendAsync<TenantDetail>(() => http.PostAsJsonAsync("api/tenants", request, Json, cancellationToken), cancellationToken);

    public Task<TenantDetail> UpdateTenantAsync(Guid id, UpdateTenantRequest request, CancellationToken cancellationToken) =>
        SendAsync<TenantDetail>(() => http.PutAsJsonAsync($"api/tenants/{id}", request, Json, cancellationToken), cancellationToken);

    public Task SetTenantStatusAsync(Guid id, bool isActive, CancellationToken cancellationToken) =>
        SendAsync(() => http.PostAsJsonAsync($"api/tenants/{id}/status", new UpdateStatusRequest(isActive), Json, cancellationToken), cancellationToken);

    public Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken) =>
        SendAsync<DashboardDto>(() => http.GetAsync("api/dashboard", cancellationToken), cancellationToken);

    public Task<IReadOnlyList<UserListItem>> GetUsersAsync(CancellationToken cancellationToken) =>
        SendAsync<IReadOnlyList<UserListItem>>(() => http.GetAsync("api/users", cancellationToken), cancellationToken);

    public Task<UserListItem> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken) =>
        SendAsync<UserListItem>(() => http.PostAsJsonAsync("api/users", request, Json, cancellationToken), cancellationToken);

    public Task SetUserStatusAsync(Guid id, bool isActive, CancellationToken cancellationToken) =>
        SendAsync(() => http.PostAsJsonAsync($"api/users/{id}/status", new UpdateStatusRequest(isActive), Json, cancellationToken), cancellationToken);

    public Task<UserListItem> UpdateUserAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken) =>
        SendAsync<UserListItem>(() => http.PutAsJsonAsync($"api/users/{id}", request, Json, cancellationToken), cancellationToken);

    public Task<IReadOnlyList<LookupItem>> GetLookupsAsync(CancellationToken cancellationToken) =>
        SendAsync<IReadOnlyList<LookupItem>>(() => http.GetAsync("api/lookups", cancellationToken), cancellationToken);

    public Task<UserListItem> CreateTenantUserAsync(Guid tenantId, CreateUserRequest request, CancellationToken cancellationToken) =>
        SendAsync<UserListItem>(() => http.PostAsJsonAsync($"api/tenants/{tenantId}/users", request, Json, cancellationToken), cancellationToken);

    public Task<TenantLocationDto> CreateTenantLocationAsync(Guid tenantId, SaveTenantLocationRequest request, CancellationToken cancellationToken) =>
        SendAsync<TenantLocationDto>(() => http.PostAsJsonAsync($"api/tenants/{tenantId}/locations", request, Json, cancellationToken), cancellationToken);

    public Task<TenantLocationDto> UpdateTenantLocationAsync(Guid tenantId, Guid locationId, SaveTenantLocationRequest request, CancellationToken cancellationToken) =>
        SendAsync<TenantLocationDto>(() => http.PutAsJsonAsync($"api/tenants/{tenantId}/locations/{locationId}", request, Json, cancellationToken), cancellationToken);

    public Task DeleteTenantLocationAsync(Guid tenantId, Guid locationId, CancellationToken cancellationToken) =>
        SendAsync(() => http.DeleteAsync($"api/tenants/{tenantId}/locations/{locationId}", cancellationToken), cancellationToken);

    public Task<UserListItem> UpdateTenantUserAsync(Guid tenantId, Guid userId, UpdateUserRequest request, CancellationToken cancellationToken) =>
        SendAsync<UserListItem>(() => http.PutAsJsonAsync($"api/tenants/{tenantId}/users/{userId}", request, Json, cancellationToken), cancellationToken);

    public Task<IReadOnlyList<NoteDto>> GetNotesAsync(CancellationToken cancellationToken) =>
        SendAsync<IReadOnlyList<NoteDto>>(() => http.GetAsync("api/notes", cancellationToken), cancellationToken);

    public Task<NoteDto> CreateNoteAsync(SaveNoteRequest request, CancellationToken cancellationToken) =>
        SendAsync<NoteDto>(() => http.PostAsJsonAsync("api/notes", request, Json, cancellationToken), cancellationToken);

    public Task<NoteDto> UpdateNoteAsync(Guid id, SaveNoteRequest request, CancellationToken cancellationToken) =>
        SendAsync<NoteDto>(() => http.PutAsJsonAsync($"api/notes/{id}", request, Json, cancellationToken), cancellationToken);

    public Task DeleteNoteAsync(Guid id, CancellationToken cancellationToken) =>
        SendAsync(() => http.DeleteAsync($"api/notes/{id}", cancellationToken), cancellationToken);

    public Task<IReadOnlyList<ClientListItem>> GetClientsAsync(CancellationToken cancellationToken) =>
        SendAsync<IReadOnlyList<ClientListItem>>(() => http.GetAsync("api/clients", cancellationToken), cancellationToken);

    public Task<ClientDetail> GetClientAsync(Guid id, CancellationToken cancellationToken) =>
        SendAsync<ClientDetail>(() => http.GetAsync($"api/clients/{id}", cancellationToken), cancellationToken);

    public Task<ClientDetail> CreateClientAsync(SaveClientRequest request, CancellationToken cancellationToken) =>
        SendAsync<ClientDetail>(() => http.PostAsJsonAsync("api/clients", request, Json, cancellationToken), cancellationToken);

    public Task<ClientDetail> UpdateClientAsync(Guid id, SaveClientRequest request, CancellationToken cancellationToken) =>
        SendAsync<ClientDetail>(() => http.PutAsJsonAsync($"api/clients/{id}", request, Json, cancellationToken), cancellationToken);

    public Task DeleteClientAsync(Guid id, CancellationToken cancellationToken) =>
        SendAsync(() => http.DeleteAsync($"api/clients/{id}", cancellationToken), cancellationToken);

    public Task<IReadOnlyList<JobDto>> GetJobsAsync(
        string? query,
        string? industry,
        string? status,
        Guid? clientId,
        CancellationToken cancellationToken)
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(query))
            parts.Add($"q={Uri.EscapeDataString(query.Trim())}");
        if (!string.IsNullOrWhiteSpace(industry))
            parts.Add($"industry={Uri.EscapeDataString(industry.Trim())}");
        if (!string.IsNullOrWhiteSpace(status))
            parts.Add($"status={Uri.EscapeDataString(status.Trim())}");
        if (clientId is Guid id)
            parts.Add($"clientId={id}");
        var path = parts.Count == 0 ? "api/jobs" : $"api/jobs?{string.Join('&', parts)}";
        return SendAsync<IReadOnlyList<JobDto>>(() => http.GetAsync(path, cancellationToken), cancellationToken);
    }

    public Task<JobDto> GetJobAsync(Guid id, CancellationToken cancellationToken) =>
        SendAsync<JobDto>(() => http.GetAsync($"api/jobs/{id}", cancellationToken), cancellationToken);

    public Task<JobDto> CreateJobAsync(Guid clientId, SaveJobRequest request, CancellationToken cancellationToken) =>
        SendAsync<JobDto>(() => http.PostAsJsonAsync($"api/clients/{clientId}/jobs", request, Json, cancellationToken), cancellationToken);

    public Task<JobDto> UpdateJobAsync(Guid id, SaveJobRequest request, CancellationToken cancellationToken) =>
        SendAsync<JobDto>(() => http.PutAsJsonAsync($"api/jobs/{id}", request, Json, cancellationToken), cancellationToken);

    public Task DeleteJobAsync(Guid id, CancellationToken cancellationToken) =>
        SendAsync(() => http.DeleteAsync($"api/jobs/{id}", cancellationToken), cancellationToken);

    public Task<JobDto> AssignJobContactsAsync(Guid jobId, AssignJobContactsRequest request, CancellationToken cancellationToken) =>
        SendAsync<JobDto>(() => http.PutAsJsonAsync($"api/jobs/{jobId}/contacts", request, Json, cancellationToken), cancellationToken);

    public Task<OrganizationPersonDto> CreateClientContactAsync(Guid clientId, SaveOrganizationPersonRequest request, CancellationToken cancellationToken) =>
        SendAsync<OrganizationPersonDto>(() => http.PostAsJsonAsync($"api/clients/{clientId}/contacts", request, Json, cancellationToken), cancellationToken);

    public Task<OrganizationPersonDto> UpdateClientContactAsync(Guid id, SaveOrganizationPersonRequest request, CancellationToken cancellationToken) =>
        SendAsync<OrganizationPersonDto>(() => http.PutAsJsonAsync($"api/client-contacts/{id}", request, Json, cancellationToken), cancellationToken);

    public Task DeleteClientContactAsync(Guid id, CancellationToken cancellationToken) =>
        SendAsync(() => http.DeleteAsync($"api/client-contacts/{id}", cancellationToken), cancellationToken);

    public Task<IReadOnlyList<VendorListItem>> GetVendorsAsync(CancellationToken cancellationToken) =>
        SendAsync<IReadOnlyList<VendorListItem>>(() => http.GetAsync("api/vendors", cancellationToken), cancellationToken);

    public Task<VendorDetail> GetVendorAsync(Guid id, CancellationToken cancellationToken) =>
        SendAsync<VendorDetail>(() => http.GetAsync($"api/vendors/{id}", cancellationToken), cancellationToken);

    public Task<VendorDetail> CreateVendorAsync(SaveVendorRequest request, CancellationToken cancellationToken) =>
        SendAsync<VendorDetail>(() => http.PostAsJsonAsync("api/vendors", request, Json, cancellationToken), cancellationToken);

    public Task<VendorDetail> UpdateVendorAsync(Guid id, SaveVendorRequest request, CancellationToken cancellationToken) =>
        SendAsync<VendorDetail>(() => http.PutAsJsonAsync($"api/vendors/{id}", request, Json, cancellationToken), cancellationToken);

    public Task DeleteVendorAsync(Guid id, CancellationToken cancellationToken) =>
        SendAsync(() => http.DeleteAsync($"api/vendors/{id}", cancellationToken), cancellationToken);

    public Task<OrganizationPersonDto> CreateVendorStaffAsync(Guid vendorId, SaveVendorStaffRequest request, CancellationToken cancellationToken) =>
        SendAsync<OrganizationPersonDto>(() => http.PostAsJsonAsync($"api/vendors/{vendorId}/staff", request, Json, cancellationToken), cancellationToken);

    public Task<OrganizationPersonDto> UpdateVendorStaffAsync(Guid id, SaveOrganizationPersonRequest request, CancellationToken cancellationToken) =>
        SendAsync<OrganizationPersonDto>(() => http.PutAsJsonAsync($"api/vendor-staff/{id}", request, Json, cancellationToken), cancellationToken);

    public Task DeleteVendorStaffAsync(Guid id, CancellationToken cancellationToken) =>
        SendAsync(() => http.DeleteAsync($"api/vendor-staff/{id}", cancellationToken), cancellationToken);

    private Task<T> SendAsync<T>(Func<Task<HttpResponseMessage>> send, CancellationToken cancellationToken) =>
        ReadAsync<T>(SendCoreAsync(send), cancellationToken);

    private async Task SendAsync(Func<Task<HttpResponseMessage>> send, CancellationToken cancellationToken)
    {
        using var response = await SendCoreAsync(send);
        if (!response.IsSuccessStatusCode)
            throw await ApiException.FromAsync(response, cancellationToken);
    }

    private async Task<HttpResponseMessage> SendCoreAsync(Func<Task<HttpResponseMessage>> send)
    {
        http.DefaultRequestHeaders.Authorization = string.IsNullOrWhiteSpace(tokens.Token)
            ? null
            : new AuthenticationHeaderValue("Bearer", tokens.Token);
        return await send();
    }

    private static async Task<T> ReadAsync<T>(Task<HttpResponseMessage> responseTask, CancellationToken cancellationToken)
    {
        using var response = await responseTask;
        if (!response.IsSuccessStatusCode)
            throw await ApiException.FromAsync(response, cancellationToken);

        var body = await response.Content.ReadFromJsonAsync<T>(Json, cancellationToken);
        return body ?? throw new ApiException((int)response.StatusCode, "The API returned an empty response.");
    }
}
