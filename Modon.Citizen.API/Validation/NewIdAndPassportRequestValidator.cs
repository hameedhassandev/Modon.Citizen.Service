using FluentValidation;
using Modon.Citizen.DTO.DTOs.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Modon.Citizen.API.Validation
{
    public class NewIdAndPassportRequestValidator: AbstractValidator<NewIdAndPassportRequestDto>
    {
        public NewIdAndPassportRequestValidator() 
        {
            RuleFor(x => x.NationalId)
           .NotEmpty().WithMessage("National ID is required")
           .Length(14).WithMessage("National ID must be exactly 14 digits");

            RuleFor(x => x.CitizenId)
              .NotEmpty()
              .WithMessage("Citizen ID is required");

            RuleFor(x => x.RequestDetails)
             .NotEmpty()
             .WithMessage("Request details is required");
        }
    }
}