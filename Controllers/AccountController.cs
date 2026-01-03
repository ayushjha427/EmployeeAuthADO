using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
//using EmployeeAuthADO.Data;
// using EmployeeAuthADO.Helpers;
using EmployeeAuthADO.Models;

namespace EmployeeAuthADO.Controllers
{
    public class AccountController : Controller
    {
        private readonly DbHelper _db;

        public AccountController(DbHelper db)
        {
            _db = db;
        }

        // ================= REGISTER =================

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string hashedPassword =
                PasswordHelper.HashPassword(model.Password);

            using var con = _db.GetConnection();
            using var cmd = new SqlCommand("sp_RegisterEmployee", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FullName", model.FullName);
            cmd.Parameters.AddWithValue("@Email", model.Email);
            cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);
            cmd.Parameters.AddWithValue("@DepartmentId", model.DepartmentId);
            cmd.Parameters.AddWithValue("@RoleId", model.RoleId);

            con.Open();
            cmd.ExecuteNonQuery();

            return RedirectToAction("Login");
        }

        // ================= LOGIN =================

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using var con = _db.GetConnection();
            using var cmd = new SqlCommand("sp_LoginEmployee", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Email", model.Email);

            con.Open();
            using var dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                string dbHash = dr["PasswordHash"].ToString();
                int roleId = (int)dr["RoleId"];
                int deptId = (int)dr["DepartmentId"];

                if (PasswordHelper.VerifyPassword(model.Password, dbHash))
                {
                    HttpContext.Session.SetInt32("EmployeeId", (int)dr["EmployeeId"]);
                    HttpContext.Session.SetInt32("RoleId", roleId);
                    HttpContext.Session.SetInt32("DepartmentId", deptId);

                    // 🔐 ROLE-WISE REDIRECT
                    if (roleId == 1)
                        return RedirectToAction("AdminDashboard", "Home");
                    else if (roleId == 2)
                        return RedirectToAction("HrDashboard", "Home");
                    else
                        return RedirectToAction("EmployeeDashboard", "Home");
                }
            }

            ModelState.AddModelError("", "Invalid Email or Password");
            return View(model);
        }

        // ================= LOGOUT =================

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
