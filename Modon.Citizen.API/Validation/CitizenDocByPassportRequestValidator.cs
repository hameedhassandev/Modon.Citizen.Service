using FluentValidation;
using Modon.Citizen.DTO.DTOs.Citizen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Modon.Citizen.API.Validation
{
    public class CitizenDocByPassportRequestValidator : AbstractValidator<CitizenPassportRequestDto>
    {
        public CitizenDocByPassportRequestValidator()
        {
            RuleFor(x => x.PassportNumber)
             .NotEmpty().WithMessage("Passport number is required")
             .Matches("^[A-Z][0-9]{8}$")
             .WithMessage("Passport number must start with a capital letter followed by 8 digits");

            RuleFor(x => x.CitizenId)
              .NotEmpty()
              .WithMessage("Citizen ID is required");
        }
    }
}