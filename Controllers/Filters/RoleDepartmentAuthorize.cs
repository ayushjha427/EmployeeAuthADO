using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;

namespace EmployeeAuthADO.Filters
{
    // FILE NAME: RoleDepartmentAuthorize.cs
    // CLASS NAME: RoleDepartmentAuthorizeAttribute
    public class RoleDepartmentAuthorizeAttribute : ActionFilterAttribute
    {
        private readonly int _roleId;
        private readonly int _departmentId;

        // roleId is mandatory, departmentId optional (0 = ignore)
        public RoleDepartmentAuthorizeAttribute(int roleId, int departmentId = 0)
        {
            _roleId = roleId;
            _departmentId = departmentId;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;

            int? roleId = session.GetInt32("RoleId");
            int? deptId = session.GetInt32("DepartmentId");

            // User not logged in
            if (roleId == null || deptId == null)
            {
                context.Result =
                    new RedirectToActionResult("Login", "Account", null);
                return;
            }

            // Role mismatch
            if (roleId.Value != _roleId)
            {
                context.Result =
                    new StatusCodeResult(StatusCodes.Status403Forbidden);
                return;
            }

            // Department mismatch (only if departmentId provided)
            if (_departmentId != 0 && deptId.Value != _departmentId)
            {
                context.Result =
                    new StatusCodeResult(StatusCodes.Status403Forbidden);
                return;
            }

            // ✅ Authorized
            base.OnActionExecuting(context);
        }
    }
}
