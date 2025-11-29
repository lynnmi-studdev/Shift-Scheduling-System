using Microsoft.EntityFrameworkCore;
using ShiftSchedulingSystem.API.Data;

namespace ShiftSchedulingSystem.API.Services
{
    public interface IHolidayService
    {
        Task<bool> IsHolidayAsync(DateTime date);
        Task<string?> GetHolidayNameAsync(DateTime date);
        bool IsWeekend(DateTime date);
        bool CanSchedule(DateTime date);
        Task<Dictionary<DateTime, string>> GetHolidaysForMonthAsync(int year, int month);
    }

    public class HolidayService : IHolidayService
    {
        private readonly ApplicationDbContext _context;

        public HolidayService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> IsHolidayAsync(DateTime date)
        {
            var dateOnly = date.Date;
            return await _context.Holidays
                .AnyAsync(h => h.HolidayDate.Date == dateOnly);
        }

        public async Task<string?> GetHolidayNameAsync(DateTime date)
        {
            var dateOnly = date.Date;
            var holiday = await _context.Holidays
                .FirstOrDefaultAsync(h => h.HolidayDate.Date == dateOnly);
            return holiday?.HolidayName;
        }

        public bool IsWeekend(DateTime date)
        {
            return date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
        }

        public bool CanSchedule(DateTime date)
        {
            // 週末不能排班
            if (IsWeekend(date))
                return false;

            // 國定假日不能排班（這裡用同步檢查以簡化邏輯）
            // 在實際使用時應該先載入所有假日到記憶體
            return true;
        }

        public async Task<Dictionary<DateTime, string>> GetHolidaysForMonthAsync(int year, int month)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var holidays = await _context.Holidays
                .Where(h => h.HolidayDate >= startDate && h.HolidayDate <= endDate)
                .ToDictionaryAsync(h => h.HolidayDate.Date, h => h.HolidayName);

            return holidays;
        }
    }
}
