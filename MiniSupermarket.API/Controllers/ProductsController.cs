using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Warehouse,Cashier")]
public sealed class ProductsController(SupermarketDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? barcode = null, [FromQuery] int? categoryId = null)
    {
        var query = context.Products.AsNoTracking().Include(product => product.Category).AsQueryable();
        if (!string.IsNullOrWhiteSpace(barcode))
            query = query.Where(product => product.Barcode.Contains(barcode));
        if (categoryId.HasValue)
            query = query.Where(product => product.CategoryId == categoryId.Value);
        return Ok(await query.OrderBy(product => product.ProductName).ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await context.Products.AsNoTracking().Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.ProductId == id);
        return product is null ? NotFound(new { message = "Không tìm thấy sản phẩm." }) : Ok(product);
    }

    [HttpGet("barcode/{barcode}")]
    public async Task<IActionResult> GetByBarcode(string barcode)
    {
        var product = await context.Products.AsNoTracking().Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.Barcode == barcode);
        return product is null ? NotFound(new { message = "Không tìm thấy sản phẩm theo mã vạch." }) : Ok(product);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Create(Product product)
    {
        if (await context.Products.AnyAsync(item => item.Barcode == product.Barcode))
            return Conflict(new { message = "Mã vạch đã tồn tại." });
        if (!await context.Categories.AnyAsync(category => category.CategoryId == product.CategoryId))
            return BadRequest(new { message = "Nhóm hàng không hợp lệ." });
        context.Products.Add(product);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = product.ProductId }, product);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Update(int id, Product update)
    {
        var product = await context.Products.FindAsync(id);
        if (product is null)
            return NotFound(new { message = "Không tìm thấy sản phẩm cần sửa." });
        if (await context.Products.AnyAsync(item => item.ProductId != id && item.Barcode == update.Barcode))
            return Conflict(new { message = "Mã vạch đã được sản phẩm khác sử dụng." });
        if (!await context.Categories.AnyAsync(category => category.CategoryId == update.CategoryId))
            return BadRequest(new { message = "Nhóm hàng không hợp lệ." });

        product.Barcode = update.Barcode;
        product.ProductName = update.ProductName;
        product.Price = update.Price;
        product.StockQuantity = update.StockQuantity;
        product.CategoryId = update.CategoryId;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await context.Products.FindAsync(id);
        if (product is null)
            return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa." });
        if (await context.OrderDetails.AnyAsync(detail => detail.ProductId == id))
            return Conflict(new { message = "Không thể xóa sản phẩm đã có trong hóa đơn." });
        context.Products.Remove(product);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
