using FluentValidation;
using Modon.Citizen.DTO.DTOs.Citizen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Modon.Citizen.API.Validation
{
    public class RegisterCitizenValidator : AbstractValidator<CreateCitizenDto>
    {
        public RegisterCitizenValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First Name is required");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last Name is required");

            RuleFor(x => x.Birthdate)
                .NotEmpty().WithMessage("Birthdate is required")
                .LessThan(DateTime.Now).WithMessage("Birthdate cannot be in the future");

            RuleFor(x => x.NationalIdNumber)
                .NotEmpty().WithMessage("National ID is required")
                .Length(14).WithMessage("National ID must be exactly 14 digits");

            RuleFor(x => x.Email)
                .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
                .WithMessage("Email must be a valid email address");

            RuleFor(x => x.Password)
           .NotEmpty().WithMessage("Password is required.")
           .Matches(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[\W_]).{8,}$")
           .WithMessage("Password must be at least 8 characters and include uppercase, lowercase, number, and symbol.");
        }
    }
}