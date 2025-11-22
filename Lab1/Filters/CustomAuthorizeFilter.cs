using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace ExaminationSystem.Filters
{
    public class CustomAuthorizeFilter : ActionFilterAttribute
    {
        RoleFeatureService _roleFeatureService;
        Feature _feature;

        public CustomAuthorizeFilter(RoleFeatureService roleFeatureService, Feature feature)
        {
            _roleFeatureService = roleFeatureService;
            _feature = feature;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var roleID = context.HttpContext.User.FindFirst(ClaimTypes.Role);

            if (roleID is null || string.IsNullOrEmpty(roleID.Value))
            {
                context.Result = new UnauthorizedObjectResult("User role not found.");
                return;
            }

            if (!Enum.TryParse(typeof(Models.Enums.Role), roleID.Value, true, out var roleObj))
            {
                context.Result = new UnauthorizedObjectResult("Invalid Role.");
                return;
            }
            var role = (Models.Enums.Role)roleObj;

            bool hasAccess = await _roleFeatureService.CheckFeatureAccess(role, _feature);

            if (!hasAccess)
            {
                context.Result = new ObjectResult("You do not have permission to access this feature.")
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
                return;
            }

            await next();
        }
    }
}
