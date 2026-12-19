using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin,Cashier")]
public class CustomersController(SupermarketDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await context.Customers.AsNoTracking().ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var customer = await context.Customers.FindAsync(id);
        return customer is null
            ? NotFound(new { message = "Không tìm thấy khách hàng!" })
            : Ok(customer);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!" });

        var result = await context.Customers.AsNoTracking()
            .Where(customer => customer.CustomerName.Contains(keyword)
                            || customer.PhoneNumber.Contains(keyword))
            .ToListAsync();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Customer newCustomer)
    {
        if (await context.Customers.AnyAsync(customer => customer.PhoneNumber == newCustomer.PhoneNumber))
            return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });

        context.Customers.Add(newCustomer);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Customer updateCustomer)
    {
        var customer = await context.Customers.FindAsync(id);
        if (customer is null)
            return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });

        if (await context.Customers.AnyAsync(existing =>
                existing.CustomerId != id && existing.PhoneNumber == updateCustomer.PhoneNumber))
            return Conflict(new { message = "Số điện thoại này đã được khách hàng khác sử dụng!" });

        customer.CustomerName = updateCustomer.CustomerName;
        customer.PhoneNumber = updateCustomer.PhoneNumber;
        customer.Address = updateCustomer.Address;
        customer.RewardPoints = updateCustomer.RewardPoints;
        customer.MembershipRank = updateCustomer.MembershipRank;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var customer = await context.Customers.FindAsync(id);
        if (customer is null)
            return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });

        context.Customers.Remove(customer);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
