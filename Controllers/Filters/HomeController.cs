using Microsoft.AspNetCore.Mvc;
using EmployeeAuthADO.Filters;

namespace EmployeeAuthADO.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // 🔐 ADMIN ONLY
        [RoleDepartmentAuthorize(roleId: 1)]
        public IActionResult AdminDashboard()
        {
            return View();
        }

        // 🔐 HR ONLY (HR Department = 1)
        [RoleDepartmentAuthorize(roleId: 2, departmentId: 1)]
        public IActionResult HrDashboard()
        {
            return View();
        }

        // 🔐 EMPLOYEE ONLY
        [RoleDepartmentAuthorize(roleId: 3)]
        public IActionResult EmployeeDashboard()
        {
            return View();
        }
    }
}
