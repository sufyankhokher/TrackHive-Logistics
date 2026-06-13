using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;
using CourierParcelTracking.DAL;
using CourierParcelTracking.Helpers;
using CourierParcelTracking.Models;

namespace CourierParcelTracking.Controllers
{
    public class AccountController : Controller
    {
        public ActionResult Login()
        {
            if (AuthHelper.IsLoggedIn(Session))
                return RedirectToAction("Index", "Dashboard");

            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var hash = PasswordHelper.HashPassword(model.Password);
            const string sql = @"SELECT UserID, FullName, Role FROM Users 
                WHERE Email = @Email AND PasswordHash = @PasswordHash AND IsActive = 1";

            var table = DBHelper.ExecuteQuery(sql,
                new SqlParameter("@Email", model.Email),
                new SqlParameter("@PasswordHash", hash));

            if (table.Rows.Count == 0)
            {
                model.ErrorMessage = "Invalid email or password.";
                return View(model);
            }

            var row = table.Rows[0];
            Session["UserID"] = Convert.ToInt32(row["UserID"]);
            Session["FullName"] = row["FullName"].ToString();
            Session["Role"] = row["Role"].ToString();

            return RedirectToAction("Index", "Dashboard");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login");
        }
    }
}
