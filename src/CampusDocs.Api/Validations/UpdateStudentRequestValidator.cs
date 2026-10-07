using CampusDocs.Api.Models;
using FluentValidation;

namespace CampusDocs.Api.Validations
{
    public class UpdateStudentRequestValidator : AbstractValidator<UpdateStudentRequest>
    {
        private static readonly List<string> AllowedStatuses = new List<string>
        {
            "Active",
            "Inactive",
            "Suspended"
        };

        public UpdateStudentRequestValidator()
        {
            RuleFor(student => student.FirstName)
                .NotEmpty()
                .WithMessage("Ad boş ola bilməz")
                .Length(3, 25)
                .WithMessage("Ad minimum 3, maksimum 25 simvol olmalıdır");

            RuleFor(student => student.LastName)
                .NotEmpty()
                .WithMessage("Soyad boş ola bilməz")
                .Length(3, 25)
                .WithMessage("Soyad minimum 3, maksimum 25 simvol olmalıdır");

            RuleFor(student => student.Age)
                .InclusiveBetween(16, 100)
                .WithMessage("Yaş 16 ilə 100 arasında olmalıdır");

            RuleFor(student => student.Email)
                .NotEmpty()
                .WithMessage("Email boş ola bilməz")
                .EmailAddress()
                .WithMessage("Email düzgün formatda deyil");

            RuleFor(student => student.Status)
                .NotEmpty()
                .WithMessage("Status boş ola bilməz")
                .Must(BeAValidStatus)
                .WithMessage("Status yalnız Active, Inactive və ya Suspended ola bilər");
        }

        private bool BeAValidStatus(string status)
        {
            return AllowedStatuses.Contains(status);
        }
    }
}
