using System.ComponentModel.DataAnnotations;

namespace CenterSystem.Application.DTOs
{
    public class SubjectDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المادة مطلوب")]
        [Display(Name = "اسم المادة")]
        public string Name { get; set; } = string.Empty;
    }
}
