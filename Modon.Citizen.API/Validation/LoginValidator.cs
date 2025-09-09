using FluentValidation;
using Modon.Citizen.DTO.DTOs.Auth;
using Modon.Citizen.DTO.DTOs.Citizen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Modon.Citizen.API.Validation
{
    public class LoginValidator : AbstractValidator<LoginRequestDto>
    {
        public LoginValidator()
        {
            RuleFor(x => x.NationalIdNumber)
             .NotEmpty()
             .WithMessage("National ID is required");

            RuleFor(x => x.Password)
              .NotEmpty()
              .WithMessage("Password is required.");
        }
    }
}