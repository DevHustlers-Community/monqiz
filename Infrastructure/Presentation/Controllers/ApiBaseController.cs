global using Domain.Exceptions;
global using FluentValidation;
global using Microsoft.AspNetCore.Authorization;
global using Microsoft.AspNetCore.Mvc;
global using ServicesAbstraction.Interfaces;
global using Shared.Dtos.Address;
global using Shared.Dtos.Result;
global using Shared.Enums;
global using System.Security.Claims;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiBaseController : ControllerBase
    {
        protected internal Guid? GetCurrentUserId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(userId, out var id) ? id : null;
        }

        protected void CheckValidator<TEntity>(IValidator<TEntity> validator, TEntity entity) where TEntity : class
        {
            var check = validator.Validate(entity);
            if (!check.IsValid)
            {
                string errors = string.Join(',', check.Errors.Select(e => e.ErrorMessage));
                throw new BadRequestException(errors);
            }
        }
    }
}