using CampusDocs.Api.Models;
using FluentValidation;

namespace CampusDocs.Api.Validations
{
    public class UpdateStudentRequestValidator : AbstractValidator<UpdateStudentRequest>
    {
        public UpdateStudentRequestValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .WithMessage("FirstName boş ola bilməz.")
                .Length(3, 25)
                .WithMessage("FirstName 3 ilə 25 simvol arasında olmalıdır.");

            RuleFor(x => x.LastName)
                .NotEmpty()
                .WithMessage("LastName boş ola bilməz.")
                .Length(3, 25)
                .WithMessage("LastName 3 ilə 25 simvol arasında olmalıdır.");

            RuleFor(x => x.Age)
                .InclusiveBetween(16, 100)
                .WithMessage("Age 16 ilə 100 arasında olmalıdır.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email boş ola bilməz.")
                .EmailAddress()
                .WithMessage("Email düzgün formatda deyil.");

            RuleFor(x => x.Status)
                .NotEmpty()
                .WithMessage("Status boş ola bilməz.")
                .Must(IsStatusValid)
                .WithMessage("Status yalnız Active, Inactive və ya Suspended ola bilər.");
        }

        private bool IsStatusValid(string? status)
        {
            if (status == "Active" || status == "Inactive" || status == "Suspended")
                return true;
            return false;
        }
    }
}
