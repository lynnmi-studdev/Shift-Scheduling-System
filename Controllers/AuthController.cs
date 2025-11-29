using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShiftSchedulingSystem.API.Data;
using ShiftSchedulingSystem.API.Models.ViewModels;

namespace ShiftSchedulingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<object>>> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "請輸入帳號和密碼"
                });
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "帳號或密碼錯誤"
                });
            }

            // 在實際專案中，這裡應該使用 JWT Token
            // 為了簡化，我們只返回使用者資訊
            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "登入成功",
                Data = new
                {
                    user.Id,
                    user.UserName,
                    user.FullName,
                    user.Email,
                    Role = user.Role.ToString()
                }
            });
        }

        [HttpGet("users")]
        public async Task<ActionResult<ApiResponse<List<object>>>> GetUsers()
        {
            var users = await _context.Users
                .Select(u => new
                {
                    u.Id,
                    u.UserName,
                    u.FullName,
                    u.Email,
                    Role = u.Role.ToString()
                })
                .ToListAsync();

            return Ok(new ApiResponse<List<object>>
            {
                Success = true,
                Message = "取得使用者列表成功",
                Data = users.Cast<object>().ToList()
            });
        }
    }
}
