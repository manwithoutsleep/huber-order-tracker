using System.Text.RegularExpressions;
using HuberOrderTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HuberOrderTracker.Api.Controllers;

/// <summary>
/// Controller for managing order-related API endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService orderService;

    /// <summary>
    /// Initializes a new instance of the <see cref="OrdersController"/> class.
    /// </summary>
    /// <param name="orderService">The order service.</param>
    public OrdersController(IOrderService orderService)
    {
        this.orderService = orderService;
    }

    /// <summary>
    /// Retrieves an order by its order number.
    /// </summary>
    /// <param name="orderId">The order number (e.g., "ORD-001").</param>
    /// <returns>The order details or an error response.</returns>
    [HttpGet("{orderId}")]
    public async Task<ActionResult<object>> GetOrder(string orderId)
    {
        // Validate order ID format (must be ORD-XXX where XXX is one or more digits)
        if (!Regex.IsMatch(orderId, @"^ORD-\d+$"))
        {
            return BadRequest(
                new
                {
                    error = new
                    {
                        code = "INVALID_ORDER_FORMAT",
                        message = "The input is not a valid order number. Please enter an order number in the format \"ORD-000\".",
                    },
                }
            );
        }

        var order = await orderService.GetOrderAsync(orderId);

        if (order == null)
        {
            return NotFound(
                new
                {
                    error = new
                    {
                        code = "ORDER_NOT_FOUND",
                        message = $"We currently have no order with order number \"{orderId}\".",
                    },
                }
            );
        }

        return Ok(order);
    }

    /// <summary>
    /// Validates if an order exists without returning a 404 error.
    /// </summary>
    /// <param name="orderId">The order number (e.g., "ORD-001").</param>
    /// <returns>A validation result indicating if the order exists.</returns>
    [HttpGet("{orderId}/validate")]
    public async Task<ActionResult<object>> ValidateOrder(string orderId)
    {
        // Validate order ID format (must be ORD-XXX where XXX is one or more digits)
        if (!Regex.IsMatch(orderId, @"^ORD-\d+$"))
        {
            return Ok(
                new
                {
                    isValid = false,
                    errorMessage = "The input is not a valid order number. Please enter an order number in the format \"ORD-000\".",
                }
            );
        }

        var order = await orderService.GetOrderAsync(orderId);

        if (order == null)
        {
            return Ok(
                new
                {
                    isValid = false,
                    errorMessage = $"We currently have no order with order number \"{orderId}\".",
                }
            );
        }

        return Ok(new { isValid = true });
    }

    /// <summary>
    /// Retrieves the status history for an order.
    /// </summary>
    /// <param name="orderId">The order number (e.g., "ORD-001").</param>
    /// <returns>The order history or an error response.</returns>
    [HttpGet("{orderId}/history")]
    public async Task<ActionResult<object>> GetOrderHistory(string orderId)
    {
        // Validate order ID format (must be ORD-XXX where XXX is one or more digits)
        if (!Regex.IsMatch(orderId, @"^ORD-\d+$"))
        {
            return BadRequest(
                new
                {
                    error = new
                    {
                        code = "INVALID_ORDER_FORMAT",
                        message = "The input is not a valid order number. Please enter an order number in the format \"ORD-000\".",
                    },
                }
            );
        }

        // Check if the order exists
        var order = await orderService.GetOrderAsync(orderId);
        if (order == null)
        {
            return NotFound(
                new
                {
                    error = new
                    {
                        code = "ORDER_NOT_FOUND",
                        message = $"We currently have no order with order number \"{orderId}\".",
                    },
                }
            );
        }

        var history = await orderService.GetOrderHistoryAsync(orderId);
        return Ok(history);
    }
}
