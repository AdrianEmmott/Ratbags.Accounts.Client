using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace Ratbags.Accounts.Client;

internal class AccountsHttpClient : IAccountsClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<AccountsHttpClient> _logger;

    public AccountsHttpClient(HttpClient httpClient, ILogger<AccountsHttpClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<Dictionary<Guid, string>?> GetUsernamesAsync(IReadOnlyList<Guid> userIds, CancellationToken ct = default)
    {
        if (userIds.Count == 0)
        {
            return new Dictionary<Guid, string>();
        }

        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/accounts/usernames", userIds, ct);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<Dictionary<Guid, string>>(cancellationToken: ct);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error calling Accounts API for usernames ({Count} ids)", userIds.Count);
            throw;
        }
    }
}
