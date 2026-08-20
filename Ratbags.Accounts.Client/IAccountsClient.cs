namespace Ratbags.Accounts.Client;

public interface IAccountsClient
{
    /// <summary>
    /// Resolves display names for a set of user ids in a single call.
    /// Ids with no matching user are omitted from the result - callers should not
    /// assume every requested id comes back.
    /// </summary>
    Task<Dictionary<Guid, string>?> GetUsernamesAsync(IReadOnlyList<Guid> userIds, CancellationToken ct = default);
}
