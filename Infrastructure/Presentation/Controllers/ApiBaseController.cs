using ServicesAbstraction.Exceptions;
using System.Security.Claims;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiBaseController : ControllerBase
    {
        protected Guid GetCurrentUserId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userId, out Guid id))
                throw new UnauthorizedAccessException();

            return id;
        }

        protected void CheckValidator<TEntity>(IValidator<TEntity> _validator, TEntity entity) where TEntity : class
        {
            var check = _validator.Validate(entity);
            if (!check.IsValid)
            {
                string errors = string.Join(',', check.Errors.Select(e => e.ErrorMessage));
                throw new BadRequestException(errors);
            }
        }
    }
}