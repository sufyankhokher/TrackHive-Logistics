using System;
using System.Web.Mvc;
using CourierParcelTracking.DAL;
using CourierParcelTracking.Helpers;
using CourierParcelTracking.Models;

namespace CourierParcelTracking.Controllers
{
    public class DashboardController : Controller
    {
        public ActionResult Index()
        {
            var redirect = AuthHelper.RequireLogin(Session);
            if (redirect != null) return redirect;

            const string sql = @"
                SELECT 
                    (SELECT COUNT(*) FROM Parcels) AS TotalParcels,
                    (SELECT COUNT(*) FROM (
                        SELECT p.ParcelID,
                            (SELECT TOP 1 Status FROM ParcelStatusLog 
                             WHERE ParcelID = p.ParcelID ORDER BY UpdatedAt DESC) AS LatestStatus
                        FROM Parcels p
                    ) x WHERE LatestStatus = 'Delivered') AS DeliveredCount,
                    (SELECT ISNULL(SUM(Charges), 0) FROM Parcels) AS TotalRevenue";

            var table = DBHelper.ExecuteQuery(sql);
            var row = table.Rows[0];

            var stats = new DashboardStats
            {
                TotalParcels = Convert.ToInt32(row["TotalParcels"]),
                DeliveredCount = Convert.ToInt32(row["DeliveredCount"]),
                TotalRevenue = Convert.ToDecimal(row["TotalRevenue"])
            };
            stats.PendingCount = stats.TotalParcels - stats.DeliveredCount;

            return View(stats);
        }
    }
}
