using Microsoft.AspNetCore.Mvc;
using EmployeeAuthADO.Filters;

namespace EmployeeAuthADO.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            
            return Content("Home Page");
        }

        // 🔐 ADMIN DASHBOARD (SESSION + ROLE)
        [SessionCheck]
        [RoleDepartmentAuthorize(roleId: 1)]
        public IActionResult AdminDashboard()
        {
            return Content(@"
                <h2>Admin Dashboard</h2>
                
                <script>
                    // ⏰ AUTO LOGOUT AFTER 1 MINUTE
                    setTimeout(function () {
                        window.location.href = '/Account/Logout';
                    }, 60000);
                </script>
            ", "text/html");
        }

        // 🔐 HR DASHBOARD (SESSION + ROLE + DEPARTMENT)
        [SessionCheck]
        [RoleDepartmentAuthorize(roleId: 2, departmentId: 1)]
        public IActionResult HrDashboard()
        {
            return Content(@"
                <h2>HR Dashboard</h2>
                <p>You will be logged out automatically after 1 minute.</p>

                <script>
                    setTimeout(function () {
                        window.location.href = '/Account/Logout';
                    }, 60000);
                </script>
            ", "text/html");
        }

        // 🔐 EMPLOYEE DASHBOARD (SESSION + ROLE)
        [SessionCheck]
        [RoleDepartmentAuthorize(roleId: 3)]
        public IActionResult EmployeeDashboard()
        {
            return Content(@"
                <h2>Employee Dashboard</h2>
                <p>You will be logged out automatically after 1 minute.</p>

                <script>
                    setTimeout(function () {
                        window.location.href = '/Account/Logout';
                    }, 60000);
                </script>
            ", "text/html");
        }
    }
}
