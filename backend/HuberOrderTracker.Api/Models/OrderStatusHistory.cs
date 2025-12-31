namespace HuberOrderTracker.Api.Models;

/// <summary>
/// Represents a status change event in an order's history.
/// </summary>
public class OrderStatusHistory
{
    /// <summary>
    /// Gets or sets the unique identifier for the history entry.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the ID of the associated order.
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// Gets or sets the status value.
    /// </summary>
    public required string Status { get; set; }

    /// <summary>
    /// Gets or sets the date and time when this status was set.
    /// </summary>
    public DateTime StatusDate { get; set; }

    /// <summary>
    /// Gets or sets additional notes about this status change.
    /// </summary>
    public required string Notes { get; set; }
}
