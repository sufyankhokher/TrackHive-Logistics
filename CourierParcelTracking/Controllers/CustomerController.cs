using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.Mvc;
using CourierParcelTracking.DAL;
using CourierParcelTracking.Helpers;
using CourierParcelTracking.Models;

namespace CourierParcelTracking.Controllers
{
    public class CustomerController : Controller
    {
        public ActionResult Index()
        {
            var redirect = AuthHelper.RequireLogin(Session);
            if (redirect != null) return redirect;

            var customers = GetAllCustomers();
            return View(customers);
        }

        public ActionResult Add()
        {
            var redirect = AuthHelper.RequireLogin(Session);
            if (redirect != null) return redirect;

            return View(new Customer());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(Customer customer)
        {
            var redirect = AuthHelper.RequireLogin(Session);
            if (redirect != null) return redirect;

            if (!ModelState.IsValid)
                return View(customer);

            const string sql = @"INSERT INTO Customers (FullName, Phone, Email, Address, City, CreatedAt)
                VALUES (@FullName, @Phone, @Email, @Address, @City, GETDATE())";

            DBHelper.ExecuteNonQuery(sql,
                new SqlParameter("@FullName", customer.FullName ?? ""),
                new SqlParameter("@Phone", customer.Phone ?? ""),
                new SqlParameter("@Email", (object)customer.Email ?? DBNull.Value),
                new SqlParameter("@Address", customer.Address ?? ""),
                new SqlParameter("@City", customer.City ?? ""));

            TempData["Success"] = "Customer added successfully.";
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var redirect = AuthHelper.RequireLogin(Session);
            if (redirect != null) return redirect;

            DBHelper.ExecuteNonQuery("DELETE FROM Customers WHERE CustomerID = @Id",
                new SqlParameter("@Id", id));

            TempData["Success"] = "Customer deleted successfully.";
            return RedirectToAction("Index");
        }

        private static List<Customer> GetAllCustomers()
        {
            const string sql = "SELECT CustomerID, FullName, Phone, Email, Address, City, CreatedAt FROM Customers ORDER BY CreatedAt DESC";
            var table = DBHelper.ExecuteQuery(sql);
            var list = new List<Customer>();

            foreach (System.Data.DataRow row in table.Rows)
            {
                list.Add(new Customer
                {
                    CustomerID = Convert.ToInt32(row["CustomerID"]),
                    FullName = row["FullName"].ToString(),
                    Phone = row["Phone"].ToString(),
                    Email = row["Email"] == DBNull.Value ? "" : row["Email"].ToString(),
                    Address = row["Address"].ToString(),
                    City = row["City"].ToString(),
                    CreatedAt = Convert.ToDateTime(row["CreatedAt"])
                });
            }

            return list;
        }
    }
}
