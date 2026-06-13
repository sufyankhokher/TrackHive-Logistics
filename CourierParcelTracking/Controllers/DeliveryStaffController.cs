using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.Mvc;
using CourierParcelTracking.DAL;
using CourierParcelTracking.Helpers;
using CourierParcelTracking.Models;

namespace CourierParcelTracking.Controllers
{
    public class DeliveryStaffController : Controller
    {
        public ActionResult Index()
        {
            var redirect = AuthHelper.RequireLogin(Session);
            if (redirect != null) return redirect;

            const string sql = "SELECT StaffID, FullName, Phone, Area, IsActive FROM DeliveryStaff ORDER BY FullName";
            var table = DBHelper.ExecuteQuery(sql);
            var list = new List<DeliveryStaff>();

            foreach (System.Data.DataRow row in table.Rows)
            {
                list.Add(new DeliveryStaff
                {
                    StaffID = Convert.ToInt32(row["StaffID"]),
                    FullName = row["FullName"].ToString(),
                    Phone = row["Phone"].ToString(),
                    Area = row["Area"].ToString(),
                    IsActive = Convert.ToBoolean(row["IsActive"])
                });
            }

            return View(list);
        }

        public ActionResult Add()
        {
            var redirect = AuthHelper.RequireLogin(Session);
            if (redirect != null) return redirect;

            return View(new DeliveryStaff { IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(DeliveryStaff staff)
        {
            var redirect = AuthHelper.RequireLogin(Session);
            if (redirect != null) return redirect;

            if (!ModelState.IsValid)
                return View(staff);

            const string sql = @"INSERT INTO DeliveryStaff (FullName, Phone, Area, IsActive)
                VALUES (@FullName, @Phone, @Area, @IsActive)";

            DBHelper.ExecuteNonQuery(sql,
                new SqlParameter("@FullName", staff.FullName ?? ""),
                new SqlParameter("@Phone", staff.Phone ?? ""),
                new SqlParameter("@Area", staff.Area ?? ""),
                new SqlParameter("@IsActive", staff.IsActive));

            TempData["Success"] = "Delivery staff added successfully.";
            return RedirectToAction("Index");
        }
    }
}
