using Microsoft.AspNetCore.Mvc;
using ShiftSchedulingSystem.API.Models.ViewModels;
using ShiftSchedulingSystem.API.Services;

namespace ShiftSchedulingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShiftController : ControllerBase
    {
        private readonly IShiftService _shiftService;
        private readonly IHolidayService _holidayService;

        public ShiftController(IShiftService shiftService, IHolidayService holidayService)
        {
            _shiftService = shiftService;
            _holidayService = holidayService;
        }

        // 取得員工排班列表
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<ApiResponse<List<ShiftResponse>>>> GetUserShifts(
            int userId, 
            [FromQuery] int year, 
            [FromQuery] int month)
        {
            var shifts = await _shiftService.GetUserShiftsAsync(userId, year, month);

            return Ok(new ApiResponse<List<ShiftResponse>>
            {
                Success = true,
                Message = "取得排班列表成功",
                Data = shifts
            });
        }

        // 建立排班
        [HttpPost]
        public async Task<ActionResult<ApiResponse<object>>> CreateShift([FromBody] CreateShiftRequest request)
        {
            var (success, message) = await _shiftService.CreateShiftAsync(request.UserId, request.ShiftDate);

            if (!success)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = message
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = message
            });
        }

        // 刪除排班
        [HttpDelete("{shiftId}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteShift(int shiftId, [FromQuery] int userId)
        {
            var (success, message) = await _shiftService.DeleteShiftAsync(shiftId, userId);

            if (!success)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = message
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = message
            });
        }

        // 取得月度班表（含日期資訊）
        [HttpGet("schedule")]
        public async Task<ActionResult<ApiResponse<MonthlySchedule>>> GetMonthlySchedule(
            [FromQuery] int year,
            [FromQuery] int month)
        {
            var schedule = await _shiftService.GetMonthlyScheduleAsync(year, month);

            return Ok(new ApiResponse<MonthlySchedule>
            {
                Success = true,
                Message = "取得班表成功",
                Data = schedule
            });
        }

        // 取得員工統計資料
        [HttpGet("statistics")]
        public async Task<ActionResult<ApiResponse<List<EmployeeStatistics>>>> GetStatistics(
            [FromQuery] int year,
            [FromQuery] int month)
        {
            var stats = await _shiftService.GetEmployeeStatisticsAsync(year, month);

            return Ok(new ApiResponse<List<EmployeeStatistics>>
            {
                Success = true,
                Message = "取得統計資料成功",
                Data = stats
            });
        }

        // 取得排行榜
        [HttpGet("rankings")]
        public async Task<ActionResult<ApiResponse<List<EmployeeRanking>>>> GetRankings(
            [FromQuery] int year,
            [FromQuery] int month)
        {
            var stats = await _shiftService.GetEmployeeStatisticsAsync(year, month);

            var rankings = stats
                .OrderByDescending(s => s.MonthlyShiftCount)
                .Select((s, index) => new EmployeeRanking
                {
                    Rank = index + 1,
                    UserId = s.UserId,
                    UserName = s.UserName,
                    FullName = s.FullName,
                    ShiftCount = s.MonthlyShiftCount
                })
                .ToList();

            return Ok(new ApiResponse<List<EmployeeRanking>>
            {
                Success = true,
                Message = "取得排行榜成功",
                Data = rankings
            });
        }
    }
}
