using CenterSystem.Application.DTOs;
using FluentValidation;

namespace CenterSystem.Application.Validators
{
    public class StudentValidator : AbstractValidator<StudentDTO>
    {
        public StudentValidator()
        {
            RuleFor(s => s.Name)
                .NotEmpty().WithMessage("الاسم مطلوب")
                .MaximumLength(100);

            RuleFor(s => s.Phone)
                .NotEmpty().WithMessage("رقم الهاتف مطلوب")
                .Matches(@"^01[0-2,5]{1}[0-9]{8}$")
                .WithMessage("رقم الهاتف غير صحيح");

            RuleFor(s => s.ParentPhone)
                .NotEmpty()
                .WithMessage("رقم هاتف الوالد مطلوب");

            RuleFor(s => s.Grade)
                .NotEmpty()
                .WithMessage("الدرجة مطلوبة");
        }
    }
}
