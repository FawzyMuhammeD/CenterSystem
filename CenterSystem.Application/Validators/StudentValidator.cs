using CenterSystem.Application.DTOs;
using FluentValidation;

namespace CenterSystem.Application.Validators
{
    public class StudentValidator : AbstractValidator<StudentDTO>
    {
        public StudentValidator()
        {
            RuleFor(s => s.Name)
                .NotEmpty().WithMessage("Name is required")
                .MaximumLength(100);

            RuleFor(s => s.Phone)
                .NotEmpty().WithMessage("Phone is required")
                .Matches(@"^01[0-2,5]{1}[0-9]{8}$")
                .WithMessage("Invalid Egyptian phone number");

            RuleFor(s => s.ParentPhone)
                .NotEmpty()
                .WithMessage("Parent phone is required");

            RuleFor(s => s.Grade)
                .NotEmpty()
                .WithMessage("Grade is required");
        }
    }
}
