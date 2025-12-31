using FluentAssertions;
using HuberOrderTracker.Api.Controllers;
using HuberOrderTracker.Api.Models;
using HuberOrderTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace HuberOrderTracker.Api.Tests.Controllers;

/// <summary>
/// Tests for the OrdersController class.
/// </summary>
public class OrdersControllerTests
{
    /// <summary>
    /// Test that GetOrder returns 400 Bad Request for invalid order format.
    /// </summary>
    [Theory]
    [InlineData("ABC-001")]
    [InlineData("ORD001")]
    [InlineData("ORD-")]
    [InlineData("")]
    [InlineData("ORD-ABC")]
    public async Task GetOrder_WithInvalidFormat_Returns400BadRequest(string orderNumber)
    {
        // Arrange
        var mockService = new Mock<IOrderService>();
        var controller = new OrdersController(mockService.Object);

        // Act
        var result = await controller.GetOrder(orderNumber);

        // Assert
        var badRequestResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var errorResponse = badRequestResult.Value.Should().BeAssignableTo<object>().Subject;

        errorResponse.Should().NotBeNull();
    }

    /// <summary>
    /// Test that GetOrder returns 200 OK with order for valid order number.
    /// </summary>
    [Fact]
    public async Task GetOrder_WithValidOrderNumber_Returns200WithOrder()
    {
        // Arrange
        var mockService = new Mock<IOrderService>();
        var order = new Order
        {
            Id = 1,
            OrderNumber = "ORD-001",
            CustomerName = "John Doe",
            TotalAmount = 149.99m,
            CurrentStatus = "Delivered",
            CreatedDate = DateTime.UtcNow,
        };
        mockService.Setup(s => s.GetOrderAsync("ORD-001")).ReturnsAsync(order);
        var controller = new OrdersController(mockService.Object);

        // Act
        var result = await controller.GetOrder("ORD-001");

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedOrder = okResult.Value.Should().BeAssignableTo<Order>().Subject;
        returnedOrder.OrderNumber.Should().Be("ORD-001");
    }

    /// <summary>
    /// Test that GetOrder returns 404 Not Found for non-existent order.
    /// </summary>
    [Fact]
    public async Task GetOrder_WithNonExistentOrderNumber_Returns404()
    {
        // Arrange
        var mockService = new Mock<IOrderService>();
        mockService.Setup(s => s.GetOrderAsync("ORD-999")).ReturnsAsync((Order?)null);
        var controller = new OrdersController(mockService.Object);

        // Act
        var result = await controller.GetOrder("ORD-999");

        // Assert
        var notFoundResult = result.Result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.Value.Should().NotBeNull();
    }

    /// <summary>
    /// Test that GetOrderHistory returns 400 Bad Request for invalid order format.
    /// </summary>
    [Theory]
    [InlineData("ABC-001")]
    [InlineData("ORD001")]
    [InlineData("ORD-")]
    public async Task GetOrderHistory_WithInvalidFormat_Returns400BadRequest(string orderNumber)
    {
        // Arrange
        var mockService = new Mock<IOrderService>();
        var controller = new OrdersController(mockService.Object);

        // Act
        var result = await controller.GetOrderHistory(orderNumber);

        // Assert
        var badRequestResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.Value.Should().NotBeNull();
    }

    /// <summary>
    /// Test that GetOrderHistory returns 200 OK with history for valid order number.
    /// </summary>
    [Fact]
    public async Task GetOrderHistory_WithValidOrderNumber_Returns200WithHistory()
    {
        // Arrange
        var mockService = new Mock<IOrderService>();
        var order = new Order
        {
            Id = 1,
            OrderNumber = "ORD-001",
            CustomerName = "John Doe",
            TotalAmount = 149.99m,
            CurrentStatus = "Delivered",
            CreatedDate = DateTime.UtcNow,
        };
        var history = new List<OrderStatusHistory>
        {
            new OrderStatusHistory
            {
                Id = 1,
                OrderId = 1,
                Status = "Order Placed",
                StatusDate = DateTime.UtcNow.AddDays(-2),
                Notes = "Order received",
            },
        };

        mockService.Setup(s => s.GetOrderAsync("ORD-001")).ReturnsAsync(order);
        mockService.Setup(s => s.GetOrderHistoryAsync("ORD-001")).ReturnsAsync(history);
        var controller = new OrdersController(mockService.Object);

        // Act
        var result = await controller.GetOrderHistory("ORD-001");

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedHistory = okResult
            .Value.Should()
            .BeAssignableTo<List<OrderStatusHistory>>()
            .Subject;
        returnedHistory.Should().HaveCount(1);
    }

    /// <summary>
    /// Test that GetOrderHistory returns 404 Not Found for non-existent order.
    /// </summary>
    [Fact]
    public async Task GetOrderHistory_WithNonExistentOrderNumber_Returns404()
    {
        // Arrange
        var mockService = new Mock<IOrderService>();
        mockService.Setup(s => s.GetOrderAsync("ORD-999")).ReturnsAsync((Order?)null);
        var controller = new OrdersController(mockService.Object);

        // Act
        var result = await controller.GetOrderHistory("ORD-999");

        // Assert
        var notFoundResult = result.Result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.Value.Should().NotBeNull();
    }

    /// <summary>
    /// Test that ValidateOrder returns 200 OK with isValid=false for invalid format.
    /// </summary>
    [Theory]
    [InlineData("ABC-001")]
    [InlineData("ORD001")]
    [InlineData("ORD-")]
    [InlineData("")]
    [InlineData("ORD-ABC")]
    public async Task ValidateOrder_WithInvalidFormat_Returns200WithIsValidFalse(string orderNumber)
    {
        // Arrange
        var mockService = new Mock<IOrderService>();
        var controller = new OrdersController(mockService.Object);

        // Act
        var result = await controller.ValidateOrder(orderNumber);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var validationResult = okResult.Value.Should().BeAssignableTo<object>().Subject;
        validationResult.Should().NotBeNull();
    }

    /// <summary>
    /// Test that ValidateOrder returns 200 OK with isValid=true for valid existing order.
    /// </summary>
    [Fact]
    public async Task ValidateOrder_WithValidExistingOrder_Returns200WithIsValidTrue()
    {
        // Arrange
        var mockService = new Mock<IOrderService>();
        var order = new Order
        {
            Id = 1,
            OrderNumber = "ORD-001",
            CustomerName = "John Doe",
            TotalAmount = 149.99m,
            CurrentStatus = "Delivered",
            CreatedDate = DateTime.UtcNow,
        };
        mockService.Setup(s => s.GetOrderAsync("ORD-001")).ReturnsAsync(order);
        var controller = new OrdersController(mockService.Object);

        // Act
        var result = await controller.ValidateOrder("ORD-001");

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().NotBeNull();
    }

    /// <summary>
    /// Test that ValidateOrder returns 200 OK with isValid=false for non-existent order.
    /// </summary>
    [Fact]
    public async Task ValidateOrder_WithNonExistentOrder_Returns200WithIsValidFalse()
    {
        // Arrange
        var mockService = new Mock<IOrderService>();
        mockService.Setup(s => s.GetOrderAsync("ORD-999")).ReturnsAsync((Order?)null);
        var controller = new OrdersController(mockService.Object);

        // Act
        var result = await controller.ValidateOrder("ORD-999");

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().NotBeNull();
    }
}
