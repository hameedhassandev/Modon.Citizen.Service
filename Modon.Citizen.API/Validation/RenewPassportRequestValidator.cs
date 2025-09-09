using FluentValidation;
using Modon.Citizen.DTO.DTOs.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Modon.Citizen.API.Validation
{
    public class RenewPassportRequestValidator : AbstractValidator<RenewPassportRequestDto>
    {
        public RenewPassportRequestValidator()
        {
            RuleFor(x => x.NationalId)
           .NotEmpty().WithMessage("National ID is required")
           .Length(14).WithMessage("National ID must be exactly 14 digits");

            RuleFor(x => x.CitizenId)
              .NotEmpty()
              .WithMessage("Citizen ID is required");

            RuleFor(x => x.PassportNumber)
               .NotEmpty().WithMessage("Passport number is required")
               .Matches("^[A-Z][0-9]{8}$")
               .WithMessage("Passport number must start with a capital letter followed by 8 digits");

        }
    }
}