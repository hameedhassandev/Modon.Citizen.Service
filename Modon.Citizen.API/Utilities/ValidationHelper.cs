using FluentValidation;
using FluentValidation.Results;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Results;

namespace Modon.Citizen.API.Utilities
{
    public static class ValidationHelper
    {
        public static IHttpActionResult Validate<T>(T model, IValidator<T> validator, ApiController controller)
        {
            if (model == null)
            {
                return new ResponseMessageResult(
                    controller.Request.CreateResponse(HttpStatusCode.BadRequest, new
                    {
                        success = false,
                        message = "Request body cannot be empty",
                        data = (object)null
                    })
                );
            }

            ValidationResult result = validator.Validate(model);

            if (!result.IsValid)
            {
                var errors = result.Errors
                    .GroupBy(e => e.PropertyName)
                    .Select(g => new
                    {
                        Field = g.Key,
                        Errors = g.Select(e => e.ErrorMessage).ToList()
                    }).ToList();

                return new ResponseMessageResult(
                    controller.Request.CreateResponse(HttpStatusCode.BadRequest, new
                    {
                        success = false,
                        message = "Validation failed",
                        data = errors
                    })
                );
            }

            return null; // null means validation passed
        }
    }
}