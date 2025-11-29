namespace ShiftSchedulingSystem.API.Models.ViewModels
{
    // 登入請求
    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    // 排班請求
    public class CreateShiftRequest
    {
        public int UserId { get; set; }
        public DateTime ShiftDate { get; set; }
    }

    // 排班回應
    public class ShiftResponse
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateTime ShiftDate { get; set; }
    }

    // 日期資訊
    public class DateInfo
    {
        public DateTime Date { get; set; }
        public bool IsWeekend { get; set; }
        public bool IsHoliday { get; set; }
        public string? HolidayName { get; set; }
        public bool CanSchedule { get; set; }
        public int EmployeeCount { get; set; }
        public List<ShiftResponse> Shifts { get; set; } = new List<ShiftResponse>();
    }

    // 月度班表
    public class MonthlySchedule
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public List<DateInfo> Dates { get; set; } = new List<DateInfo>();
    }

    // 員工統計
    public class EmployeeStatistics
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int MonthlyShiftCount { get; set; }
        public int YearlyShiftCount { get; set; }
    }

    // 老闆儀表板資料
    public class ManagerDashboard
    {
        public MonthlySchedule Schedule { get; set; } = new MonthlySchedule();
        public List<EmployeeStatistics> EmployeeStats { get; set; } = new List<EmployeeStatistics>();
        public List<EmployeeRanking> Rankings { get; set; } = new List<EmployeeRanking>();
    }

    // 員工排行
    public class EmployeeRanking
    {
        public int Rank { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int ShiftCount { get; set; }
    }

    // API 回應包裝
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
    }
}
