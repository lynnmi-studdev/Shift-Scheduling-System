using System.ComponentModel.DataAnnotations;

namespace ShiftSchedulingSystem.API.Models
{
    public class Holiday
    {
        public int Id { get; set; }
        [Required]
        public DateTime HolidayDate { get; set; }
        [Required]
        [StringLength(100)]
        public string HolidayName { get; set; } = string.Empty;
        public int Year { get; set; }
        public bool IsRecurring { get; set; } = false;
    }
}
