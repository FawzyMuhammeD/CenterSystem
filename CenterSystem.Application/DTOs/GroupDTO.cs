using CenterSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace CenterSystem.Application.DTOs
{
    public class GroupDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المجموعة مطلوب")]
        [Display(Name = "اسم المجموعة")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "المعلم مطلوب")]
        [Display(Name = "المعلم")]
        public int TeacherId { get; set; }
        public string TeacherName { get; set; } = string.Empty;

        [Required(ErrorMessage = "المادة مطلوبة")]
        [Display(Name = "المادة")]
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = string.Empty;

        [Required(ErrorMessage = "السعر مطلوب")]
        [Display(Name = "سعر الحصة / الشهر")]
        public decimal Price { get; set; }

        [Display(Name = "أقصى عدد طلاب")]
        public int MaxStudents { get; set; }

        [Display(Name = "سعر الحصة")]
        public decimal PricePerSession { get; set; }

        [Display(Name = "الرسوم الشهرية")]
        public decimal? MonthlyFee { get; set; }

        [Required(ErrorMessage = "نوع التحصيل مطلوب")]
        [Display(Name = "نوع التحصيل")]
        public BillingType BillingType { get; set; }

        /// <summary>IDs of students to assign/enroll (used in Create/Edit form binding)</summary>
        public List<int> StudentIds { get; set; } = new List<int>();

        /// <summary>Enrolled students for display (Details page)</summary>
        public List<StudentDTO> Students { get; set; } = new List<StudentDTO>();

        /// <summary>Count of enrolled students (Attendance index cards)</summary>
        public int StudentCount { get; set; }
    }
}
