using HuberOrderTracker.Api.Models;

namespace HuberOrderTracker.Api.Services;

/// <summary>
/// Service interface for order-related operations.
/// </summary>
public interface IOrderService
{
    /// <summary>
    /// Retrieves an order by its order number.
    /// </summary>
    /// <param name="orderNumber">The order number to search for (e.g., "ORD-001").</param>
    /// <returns>The order if found, otherwise null.</returns>
    Task<Order?> GetOrderAsync(string orderNumber);

    /// <summary>
    /// Retrieves the status history for an order.
    /// </summary>
    /// <param name="orderNumber">The order number to get history for (e.g., "ORD-001").</param>
    /// <returns>A list of status history entries, ordered chronologically.</returns>
    Task<List<OrderStatusHistory>> GetOrderHistoryAsync(string orderNumber);
}
