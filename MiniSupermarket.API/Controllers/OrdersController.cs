using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Cashier")]
public sealed class OrdersController(SupermarketDbContext context) : ControllerBase
{
    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(CheckoutRequest request)
    {
        if (request.Items is null || request.Items.Count == 0 || request.Items.Any(item => item.Quantity <= 0))
            return BadRequest(new { message = "Giỏ hàng trống hoặc số lượng không hợp lệ." });

        await using var transaction = await context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var requestedItems = request.Items.GroupBy(item => item.ProductId)
            .Select(group => new { ProductId = group.Key, Quantity = group.Sum(item => item.Quantity) }).ToList();
        var products = new Dictionary<int, Product>();
        foreach (var requested in requestedItems)
        {
            var product = await context.Products.FirstOrDefaultAsync(item => item.ProductId == requested.ProductId);
            if (product is null)
                return NotFound(new { message = $"Không tìm thấy sản phẩm ID {requested.ProductId}." });
            if (product.StockQuantity < requested.Quantity)
                return Conflict(new { message = $"Sản phẩm {product.ProductName} không đủ tồn kho." });
            products.Add(product.ProductId, product);
        }

        Customer? customer = null;
        if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
            customer = await context.Customers.FirstOrDefaultAsync(item => item.PhoneNumber == request.CustomerPhone.Trim());

        var order = new Order
        {
            OrderDate = DateTime.Now,
            CashierUsername = User.Identity?.Name ?? "unknown",
            CustomerId = customer?.CustomerId
        };
        foreach (var requested in requestedItems)
        {
            var product = products[requested.ProductId];
            product.StockQuantity -= requested.Quantity;
            order.Details.Add(new OrderDetail
            {
                ProductId = product.ProductId,
                Quantity = requested.Quantity,
                UnitPrice = product.Price,
                LineTotal = product.Price * requested.Quantity
            });
        }
        order.TotalAmount = order.Details.Sum(detail => detail.LineTotal);
        context.Orders.Add(order);
        await context.SaveChangesAsync();
        await transaction.CommitAsync();
        return Ok(new { orderId = order.OrderId, order.TotalAmount, order.OrderDate, customerName = customer?.CustomerName });
    }

    [HttpGet("report")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetReport([FromQuery] DateTime? date = null)
    {
        var reportDate = (date ?? DateTime.Today).Date;
        var orders = await context.Orders.AsNoTracking()
            .Include(order => order.Details).ThenInclude(detail => detail.Product)
            .Where(order => order.OrderDate >= reportDate && order.OrderDate < reportDate.AddDays(1))
            .ToListAsync();
        var bestSeller = orders.SelectMany(order => order.Details)
            .GroupBy(detail => detail.Product.ProductName)
            .OrderByDescending(group => group.Sum(detail => detail.Quantity))
            .Select(group => group.Key).FirstOrDefault() ?? "Chưa có dữ liệu";
        return Ok(new
        {
            date = reportDate,
            totalOrders = orders.Count,
            totalRevenue = orders.Sum(order => order.TotalAmount),
            bestSeller
        });
    }

    public sealed record CheckoutRequest(string? CustomerPhone, List<CheckoutItem>? Items);
    public sealed record CheckoutItem(int ProductId, int Quantity);
}
