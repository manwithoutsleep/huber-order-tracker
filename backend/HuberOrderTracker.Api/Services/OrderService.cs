using HuberOrderTracker.Api.Models;

namespace HuberOrderTracker.Api.Services;

/// <summary>
/// Service for managing order operations.
/// </summary>
public class OrderService : IOrderService
{
    private readonly List<Order> orders;
    private readonly List<OrderStatusHistory> orderHistory;

    /// <summary>
    /// Initializes a new instance of the <see cref="OrderService"/> class.
    /// </summary>
    public OrderService()
    {
        // Seed data based on the specification
        orders = new List<Order>
        {
            new Order
            {
                Id = 1,
                OrderNumber = "ORD-001",
                CustomerName = "John Doe",
                TotalAmount = 149.99m,
                CurrentStatus = "Delivered",
                CreatedDate = new DateTime(2025, 12, 28, 10, 30, 0, DateTimeKind.Utc),
            },
            new Order
            {
                Id = 2,
                OrderNumber = "ORD-002",
                CustomerName = "Jane Smith",
                TotalAmount = 89.50m,
                CurrentStatus = "Shipped",
                CreatedDate = new DateTime(2025, 12, 29, 8, 15, 0, DateTimeKind.Utc),
            },
            new Order
            {
                Id = 3,
                OrderNumber = "ORD-003",
                CustomerName = "Bob Wilson",
                TotalAmount = 234.00m,
                CurrentStatus = "Processing",
                CreatedDate = new DateTime(2025, 12, 30, 14, 0, 0, DateTimeKind.Utc),
            },
            new Order
            {
                Id = 4,
                OrderNumber = "ORD-004",
                CustomerName = "Alice Brown",
                TotalAmount = 67.25m,
                CurrentStatus = "Order Placed",
                CreatedDate = new DateTime(2025, 12, 30, 16, 45, 0, DateTimeKind.Utc),
            },
            new Order
            {
                Id = 5,
                OrderNumber = "ORD-005",
                CustomerName = "Charlie Davis",
                TotalAmount = 199.99m,
                CurrentStatus = "Cancelled",
                CreatedDate = new DateTime(2025, 12, 27, 9, 0, 0, DateTimeKind.Utc),
            },
        };

        orderHistory = new List<OrderStatusHistory>
        {
            // ORD-001 history (Delivered)
            new OrderStatusHistory
            {
                Id = 1,
                OrderId = 1,
                Status = "Order Placed",
                StatusDate = new DateTime(2025, 12, 28, 10, 30, 0, DateTimeKind.Utc),
                Notes = "Order received and confirmed",
            },
            new OrderStatusHistory
            {
                Id = 2,
                OrderId = 1,
                Status = "Processing",
                StatusDate = new DateTime(2025, 12, 28, 14, 0, 0, DateTimeKind.Utc),
                Notes = "Order is being prepared",
            },
            new OrderStatusHistory
            {
                Id = 3,
                OrderId = 1,
                Status = "Shipped",
                StatusDate = new DateTime(2025, 12, 29, 9, 15, 0, DateTimeKind.Utc),
                Notes = "Package handed to carrier",
            },
            new OrderStatusHistory
            {
                Id = 4,
                OrderId = 1,
                Status = "Out for Delivery",
                StatusDate = new DateTime(2025, 12, 30, 7, 0, 0, DateTimeKind.Utc),
                Notes = "Package is out for delivery",
            },
            new OrderStatusHistory
            {
                Id = 5,
                OrderId = 1,
                Status = "Delivered",
                StatusDate = new DateTime(2025, 12, 30, 15, 30, 0, DateTimeKind.Utc),
                Notes = "Package delivered successfully",
            },
            // ORD-002 history (Shipped)
            new OrderStatusHistory
            {
                Id = 6,
                OrderId = 2,
                Status = "Order Placed",
                StatusDate = new DateTime(2025, 12, 29, 8, 15, 0, DateTimeKind.Utc),
                Notes = "Order received and confirmed",
            },
            new OrderStatusHistory
            {
                Id = 7,
                OrderId = 2,
                Status = "Processing",
                StatusDate = new DateTime(2025, 12, 29, 12, 0, 0, DateTimeKind.Utc),
                Notes = "Order is being prepared",
            },
            new OrderStatusHistory
            {
                Id = 8,
                OrderId = 2,
                Status = "Shipped",
                StatusDate = new DateTime(2025, 12, 30, 10, 0, 0, DateTimeKind.Utc),
                Notes = "Package handed to carrier",
            },
            // ORD-003 history (Processing)
            new OrderStatusHistory
            {
                Id = 9,
                OrderId = 3,
                Status = "Order Placed",
                StatusDate = new DateTime(2025, 12, 30, 14, 0, 0, DateTimeKind.Utc),
                Notes = "Order received and confirmed",
            },
            new OrderStatusHistory
            {
                Id = 10,
                OrderId = 3,
                Status = "Processing",
                StatusDate = new DateTime(2025, 12, 30, 16, 30, 0, DateTimeKind.Utc),
                Notes = "Order is being prepared",
            },
            // ORD-004 history (Order Placed)
            new OrderStatusHistory
            {
                Id = 11,
                OrderId = 4,
                Status = "Order Placed",
                StatusDate = new DateTime(2025, 12, 30, 16, 45, 0, DateTimeKind.Utc),
                Notes = "Order received and confirmed",
            },
            // ORD-005 history (Cancelled)
            new OrderStatusHistory
            {
                Id = 12,
                OrderId = 5,
                Status = "Order Placed",
                StatusDate = new DateTime(2025, 12, 27, 9, 0, 0, DateTimeKind.Utc),
                Notes = "Order received and confirmed",
            },
            new OrderStatusHistory
            {
                Id = 13,
                OrderId = 5,
                Status = "Cancelled",
                StatusDate = new DateTime(2025, 12, 27, 11, 30, 0, DateTimeKind.Utc),
                Notes = "Order cancelled by customer",
            },
        };
    }

    /// <inheritdoc/>
    public Task<Order?> GetOrderAsync(string orderNumber)
    {
        var order = orders.FirstOrDefault(o => o.OrderNumber == orderNumber);
        return Task.FromResult(order);
    }

    /// <inheritdoc/>
    public Task<List<OrderStatusHistory>> GetOrderHistoryAsync(string orderNumber)
    {
        var order = orders.FirstOrDefault(o => o.OrderNumber == orderNumber);
        if (order == null)
        {
            return Task.FromResult(new List<OrderStatusHistory>());
        }

        var history = orderHistory
            .Where(h => h.OrderId == order.Id)
            .OrderBy(h => h.StatusDate)
            .ToList();

        return Task.FromResult(history);
    }
}
