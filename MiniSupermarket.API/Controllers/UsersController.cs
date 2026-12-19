using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public sealed class UsersController(SupermarketDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await context.Users.AsNoTracking().OrderBy(user => user.UserId)
            .Select(user => new UserSummary(user.UserId, user.Username, user.FullName, user.Role, user.FunctionScope, user.Email, user.IsActive))
            .ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password)
            || string.IsNullOrWhiteSpace(request.FullName))
            return BadRequest(new { message = "Vui lòng nhập tài khoản, mật khẩu và họ tên." });
        if (request.Password.Length < 6)
            return BadRequest(new { message = "Mật khẩu phải có ít nhất 6 ký tự." });
        if (!ValidRoles.Contains(request.Role))
            return BadRequest(new { message = "Vai trò không hợp lệ." });
        if (await context.Users.AnyAsync(user => user.Username == request.Username.Trim()))
            return Conflict(new { message = "Tên tài khoản đã tồn tại." });

        var user = new User
        {
            Username = request.Username.Trim(),
            Password = request.Password,
            FullName = request.FullName.Trim(),
            Role = request.Role,
            FunctionScope = ScopeFor(request.Role),
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            IsActive = true
        };
        context.Users.Add(user);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = user.UserId }, ToSummary(user));
    }

    [HttpPut("{username}/password")]
    public async Task<IActionResult> ResetPassword(string username, ResetPasswordRequest request)
    {
        var user = await FindUserAsync(username);
        if (user is null) return NotFound(new { message = "Không tìm thấy tài khoản." });
        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
            return BadRequest(new { message = "Mật khẩu phải có ít nhất 6 ký tự." });
        user.Password = request.Password;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("{username}/status")]
    public async Task<IActionResult> ToggleStatus(string username)
    {
        var user = await FindUserAsync(username);
        if (user is null) return NotFound(new { message = "Không tìm thấy tài khoản." });
        if (string.Equals(User.Identity?.Name, user.Username, StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { message = "Không thể khóa tài khoản đang đăng nhập." });
        user.IsActive = !user.IsActive;
        await context.SaveChangesAsync();
        return Ok(ToSummary(user));
    }

    private Task<User?> FindUserAsync(string username) =>
        context.Users.FirstOrDefaultAsync(user => user.Username == username);

    private static UserSummary ToSummary(User user) =>
        new(user.UserId, user.Username, user.FullName, user.Role, user.FunctionScope, user.Email, user.IsActive);

    private static string ScopeFor(string role) => role switch
    {
        "Admin" => "Toàn quyền toàn bộ hệ thống",
        "Cashier" => "Màn hình POS, Khách hàng thành viên",
        _ => "Sản phẩm, Nhóm hàng, Nhập xuất kho"
    };

    private static readonly string[] ValidRoles = ["Admin", "Cashier", "Warehouse"];

    public sealed record UserSummary(int UserId, string Username, string FullName, string Role, string FunctionScope, string? Email, bool IsActive);
    public sealed record CreateUserRequest(string Username, string Password, string FullName, string Role, string? Email);
    public sealed record ResetPasswordRequest(string Password);
}
