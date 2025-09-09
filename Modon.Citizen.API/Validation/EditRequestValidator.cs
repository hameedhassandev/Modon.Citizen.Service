using FluentValidation;
using Modon.Citizen.DTO.DTOs.Citizen;
using Modon.Citizen.DTO.DTOs.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Modon.Citizen.API.Validation
{
    public class EditRequestValidator : AbstractValidator<EditReqeustDto>
    {
        public EditRequestValidator()
        {
            RuleFor(x => x.CitizenId)
              .NotEmpty()
              .WithMessage("Citizen ID is required");

            RuleFor(x => x.RequestId)
            .NotEmpty()
            .WithMessage("Request ID is required");

            RuleFor(x => x.Comments)
             .NotEmpty()
             .WithMessage("Comments is required");

        }
    }
}