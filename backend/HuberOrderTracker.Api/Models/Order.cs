namespace HuberOrderTracker.Api.Models;

/// <summary>
/// Represents an order in the system.
/// </summary>
public class Order
{
    /// <summary>
    /// Gets or sets the unique identifier for the order.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the order number (e.g., "ORD-001").
    /// </summary>
    public required string OrderNumber { get; set; }

    /// <summary>
    /// Gets or sets the customer name.
    /// </summary>
    public required string CustomerName { get; set; }

    /// <summary>
    /// Gets or sets the total amount of the order.
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Gets or sets the current status of the order.
    /// </summary>
    public required string CurrentStatus { get; set; }

    /// <summary>
    /// Gets or sets the date the order was created.
    /// </summary>
    public DateTime CreatedDate { get; set; }
}
