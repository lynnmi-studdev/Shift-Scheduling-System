using Microsoft.EntityFrameworkCore;
using ShiftSchedulingSystem.API.Data;
using ShiftSchedulingSystem.API.Models;
using ShiftSchedulingSystem.API.Models.ViewModels;

namespace ShiftSchedulingSystem.API.Services
{
    public interface IShiftService
    {
        Task<(bool Success, string Message)> CreateShiftAsync(int userId, DateTime shiftDate);
        Task<(bool Success, string Message)> DeleteShiftAsync(int shiftId, int userId);
        Task<List<ShiftResponse>> GetUserShiftsAsync(int userId, int year, int month);
        Task<MonthlySchedule> GetMonthlyScheduleAsync(int year, int month);
        Task<List<EmployeeStatistics>> GetEmployeeStatisticsAsync(int year, int month);
    }

    public class ShiftService : IShiftService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHolidayService _holidayService;

        public ShiftService(ApplicationDbContext context, IHolidayService holidayService)
        {
            _context = context;
            _holidayService = holidayService;
        }

        public async Task<(bool Success, string Message)> CreateShiftAsync(int userId, DateTime shiftDate)
        {
            var date = shiftDate.Date;
            var now = DateTime.Now;
            var nextMonth = new DateTime(now.Year, now.Month, 1).AddMonths(1);
            var nextMonthEnd = nextMonth.AddMonths(1).AddDays(-1);

            // 驗證：只能排下個月的班
            if (date < nextMonth || date > nextMonthEnd)
            {
                return (false, $"只能排下個月 ({nextMonth:yyyy/MM}) 的班");
            }

            // 驗證：週末不能排班
            if (_holidayService.IsWeekend(date))
            {
                return (false, "週末不能排班");
            }

            // 驗證：國定假日不能排班
            if (await _holidayService.IsHolidayAsync(date))
            {
                var holidayName = await _holidayService.GetHolidayNameAsync(date);
                return (false, $"{holidayName} 不能排班");
            }

            // 驗證：檢查是否已經排過這一天
            var existingShift = await _context.Shifts
                .AnyAsync(s => s.UserId == userId && s.ShiftDate.Date == date);

            if (existingShift)
            {
                return (false, "您已經排過這一天的班了");
            }

            // 驗證：每天最多2位員工
            var dailyShiftCount = await _context.Shifts
                .CountAsync(s => s.ShiftDate.Date == date);

            if (dailyShiftCount >= 2)
            {
                return (false, "這一天已經有2位員工排班了");
            }

            // 驗證：該員工當月排班數量（至少6天，最多15天）
            var monthStart = new DateTime(date.Year, date.Month, 1);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);

            var monthlyShiftCount = await _context.Shifts
                .CountAsync(s => s.UserId == userId && s.ShiftDate >= monthStart && s.ShiftDate <= monthEnd);

            if (monthlyShiftCount >= 15)
            {
                return (false, "本月最多只能排15天班");
            }

            // 建立排班
            var shift = new Shift
            {
                UserId = userId,
                ShiftDate = date,
                CreatedAt = DateTime.Now
            };

            _context.Shifts.Add(shift);
            await _context.SaveChangesAsync();

            return (true, "排班成功");
        }

        public async Task<(bool Success, string Message)> DeleteShiftAsync(int shiftId, int userId)
        {
            var shift = await _context.Shifts.FindAsync(shiftId);

            if (shift == null)
            {
                return (false, "找不到此排班記錄");
            }

            if (shift.UserId != userId)
            {
                return (false, "您無權刪除此排班記錄");
            }

            var now = DateTime.Now;
            var nextMonth = new DateTime(now.Year, now.Month, 1).AddMonths(1);
            var nextMonthEnd = nextMonth.AddMonths(1).AddDays(-1);

            // 只能刪除下個月的排班
            if (shift.ShiftDate < nextMonth || shift.ShiftDate > nextMonthEnd)
            {
                return (false, "只能刪除下個月的排班");
            }

            _context.Shifts.Remove(shift);
            await _context.SaveChangesAsync();

            return (true, "取消排班成功");
        }

        public async Task<List<ShiftResponse>> GetUserShiftsAsync(int userId, int year, int month)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var shifts = await _context.Shifts
                .Include(s => s.User)
                .Where(s => s.UserId == userId && s.ShiftDate >= startDate && s.ShiftDate <= endDate)
                .OrderBy(s => s.ShiftDate)
                .Select(s => new ShiftResponse
                {
                    Id = s.Id,
                    UserId = s.UserId,
                    UserName = s.User.UserName,
                    FullName = s.User.FullName,
                    ShiftDate = s.ShiftDate
                })
                .ToListAsync();

            return shifts;
        }

        public async Task<MonthlySchedule> GetMonthlyScheduleAsync(int year, int month)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            // 取得該月所有排班
            var shifts = await _context.Shifts
                .Include(s => s.User)
                .Where(s => s.ShiftDate >= startDate && s.ShiftDate <= endDate)
                .Select(s => new ShiftResponse
                {
                    Id = s.Id,
                    UserId = s.UserId,
                    UserName = s.User.UserName,
                    FullName = s.User.FullName,
                    ShiftDate = s.ShiftDate
                })
                .ToListAsync();

            // 取得該月所有假日
            var holidays = await _holidayService.GetHolidaysForMonthAsync(year, month);

            // 建立每一天的資訊
            var dates = new List<DateInfo>();
            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                var isWeekend = _holidayService.IsWeekend(date);
                var isHoliday = holidays.ContainsKey(date);
                var holidayName = isHoliday ? holidays[date] : null;
                var dayShifts = shifts.Where(s => s.ShiftDate.Date == date).ToList();

                dates.Add(new DateInfo
                {
                    Date = date,
                    IsWeekend = isWeekend,
                    IsHoliday = isHoliday,
                    HolidayName = holidayName,
                    CanSchedule = !isWeekend && !isHoliday,
                    EmployeeCount = dayShifts.Count,
                    Shifts = dayShifts
                });
            }

            return new MonthlySchedule
            {
                Year = year,
                Month = month,
                Dates = dates
            };
        }

        public async Task<List<EmployeeStatistics>> GetEmployeeStatisticsAsync(int year, int month)
        {
            var employees = await _context.Users
                .Where(u => u.Role == UserRole.Employee)
                .ToListAsync();

            var monthStart = new DateTime(year, month, 1);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);
            var yearStart = new DateTime(year, 1, 1);
            var yearEnd = new DateTime(year, 12, 31);

            var stats = new List<EmployeeStatistics>();

            foreach (var employee in employees)
            {
                var monthlyCount = await _context.Shifts
                    .CountAsync(s => s.UserId == employee.Id && s.ShiftDate >= monthStart && s.ShiftDate <= monthEnd);

                var yearlyCount = await _context.Shifts
                    .CountAsync(s => s.UserId == employee.Id && s.ShiftDate >= yearStart && s.ShiftDate <= yearEnd);

                stats.Add(new EmployeeStatistics
                {
                    UserId = employee.Id,
                    UserName = employee.UserName,
                    FullName = employee.FullName,
                    MonthlyShiftCount = monthlyCount,
                    YearlyShiftCount = yearlyCount
                });
            }

            return stats.OrderByDescending(s => s.MonthlyShiftCount).ToList();
        }
    }
}
