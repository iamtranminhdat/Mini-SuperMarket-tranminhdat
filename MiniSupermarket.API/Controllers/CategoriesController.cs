using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CategoriesController(SupermarketDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await context.Categories.AsNoTracking().ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await context.Categories.FindAsync(id);
        return category is null
            ? NotFound(new { message = "Không tìm thấy nhóm hàng!" })
            : Ok(category);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "Vui lòng nhập từ khóa!" });

        var result = await context.Categories.AsNoTracking()
            .Where(category => category.CategoryName.Contains(keyword))
            .ToListAsync();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Category newCategory)
    {
        context.Categories.Add(newCategory);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = newCategory.CategoryId }, newCategory);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Category updateCategory)
    {
        var category = await context.Categories.FindAsync(id);
        if (category is null)
            return NotFound(new { message = "Không tìm thấy nhóm hàng cần sửa!" });

        category.CategoryName = updateCategory.CategoryName;
        category.Description = updateCategory.Description;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await context.Categories.FindAsync(id);
        if (category is null)
            return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa!" });
        if (await context.Products.AnyAsync(product => product.CategoryId == id))
            return Conflict(new { message = "Không thể xóa nhóm hàng đang có sản phẩm liên kết!" });

        context.Categories.Remove(category);
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("admin-dashboard")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAdminDashboard() =>
        Ok(new { message = "Chào mừng Admin! Bạn có toàn quyền quản trị hệ thống Tạp hóa Thanh Bình." });

    [HttpGet("staff-pos")]
    [Authorize(Roles = "Admin,Cashier")]
    public IActionResult GetStaffPos() =>
        Ok(new { message = "Màn hình POS Tạp hóa Thanh Bình sẵn sàng phục vụ." });
}
