using Microsoft.Extensions.DependencyInjection;

namespace Ratbags.Accounts.Client;

public static class AccountsClientServiceCollectionExtensions
{
    /// <summary>
    /// Registers IAccountsClient as a typed HttpClient pointed at the given
    /// Ratbags.Accounts.API base url (e.g. "https://localhost:5031").
    /// </summary>
    public static IServiceCollection AddAccountsClient(this IServiceCollection services, string baseUrl)
    {
        services.AddHttpClient<IAccountsClient, AccountsHttpClient>(client =>
        {
            client.BaseAddress = new Uri(baseUrl);
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        return services;
    }
}
