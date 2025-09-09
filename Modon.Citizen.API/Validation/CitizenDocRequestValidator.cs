using FluentValidation;
using Modon.Citizen.DTO.DTOs.Citizen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Modon.Citizen.API.Validation
{
    public class CitizenDocRequestValidator : AbstractValidator<CitizenDocumentRequestDto>
    {
        public CitizenDocRequestValidator()
        {
            RuleFor(x => x.NationalId)
            .NotEmpty().WithMessage("National ID is required")
            .Length(14).WithMessage("National ID must be exactly 14 digits");

            RuleFor(x => x.CitizenId)
              .NotEmpty()
              .WithMessage("Citizen ID is required");
        }
    }
}