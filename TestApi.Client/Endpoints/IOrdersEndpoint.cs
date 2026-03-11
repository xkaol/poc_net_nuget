using TestApi.Client.Models;

namespace TestApi.Client.Endpoints;

/// <summary>
/// Operations for the Orders resource.
/// </summary>
public interface IOrdersEndpoint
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
