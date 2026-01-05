using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EmployeeAuthADO.Filters   // ✅ SAME AS RoleDepartmentAuthorize
{
    public class SessionCheckAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var employeeId = context.HttpContext.Session.GetInt32("EmployeeId");

            if (employeeId == null)
            {
                context.Result = new RedirectToActionResult(
                    "Login",
                    "Account",
                    new { message = "SessionExpired" }
                );
            }
        }
    }
}
