using System.Net.Http.Json;
using System.Text.Json;

namespace TenantHub.Web.Api;

public sealed class ApiException(int status, string message) : Exception(message)
{
    public int Status { get; } = status;

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public static async Task<ApiException> FromAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var status = (int)response.StatusCode;
        var message = status switch
        {
            401 => "Your session expired. Sign in again.",
            403 => "You do not have access to that action.",
            404 => "That item was not found.",
            _ => "The request could not be completed."
        };

        try
        {
            var problem = await response.Content.ReadFromJsonAsync<ProblemBody>(Json, cancellationToken);
            if (!string.IsNullOrWhiteSpace(problem?.Detail))
                message = problem.Detail;
            else if (problem?.Errors is { Count: > 0 })
                message = problem.Errors.SelectMany(pair => pair.Value).FirstOrDefault() ?? message;
            else if (!string.IsNullOrWhiteSpace(problem?.Title))
                message = problem.Title;
        }
        catch (JsonException)
        {
        }

        return new ApiException(status, message);
    }

    private sealed record ProblemBody(string? Title, string? Detail, Dictionary<string, string[]>? Errors);
}
