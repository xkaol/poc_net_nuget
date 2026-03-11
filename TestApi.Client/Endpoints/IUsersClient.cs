using TestApi.Client.Models;

namespace TestApi.Client.Endpoints;

/// <summary>
/// Client for the Users resource of the Test API.
/// </summary>
public interface IUsersClient
{
    /// <summary>
    /// Retrieves all users.
    /// </summary>
    Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a user by their identifier.
    /// </summary>
    Task<User> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new user.
    /// </summary>
    Task<User> CreateAsync(User user, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing user.
    /// </summary>
    Task<User> UpdateAsync(string id, User user, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a user by their identifier.
    /// </summary>
    Task DeleteAsync(string id, CancellationToken cancellationToken = default);
}
