using TestApi.Client.Models;

namespace TestApi.Client.Endpoints;

/// <summary>
/// Client for the Orders resource of the Test API.
/// </summary>
public interface IOrdersClient
{
    /// <summary>
    /// Retrieves all orders.
    /// </summary>
    Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves an order by its identifier.
    /// </summary>
    Task<Order> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new order.
    /// </summary>
    Task<Order> CreateAsync(Order order, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes an order by its identifier.
    /// </summary>
    Task DeleteAsync(string id, CancellationToken cancellationToken = default);
}
