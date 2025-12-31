using FluentAssertions;
using HuberOrderTracker.Api.Models;
using HuberOrderTracker.Api.Services;

namespace HuberOrderTracker.Api.Tests.Services;

/// <summary>
/// Tests for the OrderService class.
/// </summary>
public class OrderServiceTests
{
    /// <summary>
    /// GREEN: Test that GetOrderAsync returns an order when given a valid order number.
    /// </summary>
    [Fact]
    public async Task GetOrderAsync_WithValidOrderNumber_ReturnsOrder()
    {
        // Arrange
        var service = new OrderService();
        var orderNumber = "ORD-001";

        // Act
        var result = await service.GetOrderAsync(orderNumber);

        // Assert
        result.Should().NotBeNull();
        result!.OrderNumber.Should().Be(orderNumber);
        result.CustomerName.Should().NotBeNullOrEmpty();
        result.TotalAmount.Should().BeGreaterThan(0);
        result.CurrentStatus.Should().NotBeNullOrEmpty();
    }

    /// <summary>
    /// Test that GetOrderAsync returns null when given an invalid order number.
    /// </summary>
    [Fact]
    public async Task GetOrderAsync_WithInvalidOrderNumber_ReturnsNull()
    {
        // Arrange
        var service = new OrderService();
        var orderNumber = "ORD-999";

        // Act
        var result = await service.GetOrderAsync(orderNumber);

        // Assert
        result.Should().BeNull();
    }

    /// <summary>
    /// Test that GetOrderHistoryAsync returns history for a valid order number.
    /// </summary>
    [Fact]
    public async Task GetOrderHistoryAsync_WithValidOrderNumber_ReturnsHistory()
    {
        // Arrange
        var service = new OrderService();
        var orderNumber = "ORD-001";

        // Act
        var result = await service.GetOrderHistoryAsync(orderNumber);

        // Assert
        result.Should().NotBeEmpty();
        result.Should().BeInAscendingOrder(h => h.StatusDate);
        result.First().Status.Should().Be("Order Placed");
    }

    /// <summary>
    /// Test that GetOrderHistoryAsync returns an empty list for an invalid order number.
    /// </summary>
    [Fact]
    public async Task GetOrderHistoryAsync_WithInvalidOrderNumber_ReturnsEmptyList()
    {
        // Arrange
        var service = new OrderService();
        var orderNumber = "ORD-999";

        // Act
        var result = await service.GetOrderHistoryAsync(orderNumber);

        // Assert
        result.Should().BeEmpty();
    }
}
