using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;
using CourierParcelTracking.DAL;
using CourierParcelTracking.Helpers;
using CourierParcelTracking.Models;

namespace CourierParcelTracking.Controllers
{
    public class ParcelController : Controller
    {
        public ActionResult Index()
        {
            var redirect = AuthHelper.RequireLogin(Session);
            if (redirect != null) return redirect;

            const string sql = @"
                SELECT p.ParcelID, p.TrackingNumber, p.WeightKG, p.Charges, p.RegisteredAt,
                    s.FullName AS SenderName, r.FullName AS ReceiverName,
                    (SELECT TOP 1 Status FROM ParcelStatusLog WHERE ParcelID = p.ParcelID ORDER BY UpdatedAt DESC) AS CurrentStatus,
                    (SELECT TOP 1 Location FROM ParcelStatusLog WHERE ParcelID = p.ParcelID ORDER BY UpdatedAt DESC) AS CurrentLocation
                FROM Parcels p
                INNER JOIN Customers s ON p.SenderID = s.CustomerID
                INNER JOIN Customers r ON p.ReceiverID = r.CustomerID
                ORDER BY p.RegisteredAt DESC";

            var table = DBHelper.ExecuteQuery(sql);
            var list = MapParcels(table);
            return View(list);
        }

        public ActionResult Register()
        {
            var redirect = AuthHelper.RequireLogin(Session);
            if (redirect != null) return redirect;

            var model = new ParcelRegisterViewModel
            {
                Customers = GetCustomerList()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(ParcelRegisterViewModel model)
        {
            var redirect = AuthHelper.RequireLogin(Session);
            if (redirect != null) return redirect;

            model.Customers = GetCustomerList();

            if (!ModelState.IsValid)
                return View(model);

            var trackingNumber = GenerateTrackingNumber();
            var userId = AuthHelper.GetUserId(Session);

            const string insertParcel = @"
                INSERT INTO Parcels (TrackingNumber, SenderID, ReceiverID, WeightKG, Description, Charges, RegisteredAt, RegisteredBy)
                VALUES (@TrackingNumber, @SenderID, @ReceiverID, @WeightKG, @Description, @Charges, GETDATE(), @RegisteredBy);
                SELECT SCOPE_IDENTITY();";

            var parcelIdObj = DBHelper.ExecuteScalar(insertParcel,
                new SqlParameter("@TrackingNumber", trackingNumber),
                new SqlParameter("@SenderID", model.SenderID),
                new SqlParameter("@ReceiverID", model.ReceiverID),
                new SqlParameter("@WeightKG", model.WeightKG),
                new SqlParameter("@Description", (object)model.Description ?? DBNull.Value),
                new SqlParameter("@Charges", model.Charges),
                new SqlParameter("@RegisteredBy", userId));

            var parcelId = Convert.ToInt32(parcelIdObj);

            const string insertLog = @"
                INSERT INTO ParcelStatusLog (ParcelID, Status, Location, Remarks, UpdatedAt, UpdatedBy)
                VALUES (@ParcelID, 'Registered', 'Main Hub', 'Parcel registered in system', GETDATE(), @UpdatedBy)";

            DBHelper.ExecuteNonQuery(insertLog,
                new SqlParameter("@ParcelID", parcelId),
                new SqlParameter("@UpdatedBy", userId));

            TempData["Success"] = "Parcel registered. Tracking number: " + trackingNumber;
            return RedirectToAction("Index");
        }

        public ActionResult UpdateStatus(int id)
        {
            var redirect = AuthHelper.RequireLogin(Session);
            if (redirect != null) return redirect;

            const string sql = @"
                SELECT p.ParcelID, p.TrackingNumber,
                    s.FullName AS SenderName, r.FullName AS ReceiverName,
                    (SELECT TOP 1 Status FROM ParcelStatusLog WHERE ParcelID = p.ParcelID ORDER BY UpdatedAt DESC) AS CurrentStatus
                FROM Parcels p
                INNER JOIN Customers s ON p.SenderID = s.CustomerID
                INNER JOIN Customers r ON p.ReceiverID = r.CustomerID
                WHERE p.ParcelID = @Id";

            var table = DBHelper.ExecuteQuery(sql, new SqlParameter("@Id", id));
            if (table.Rows.Count == 0)
                return RedirectToAction("Index");

            var row = table.Rows[0];
            var model = new ParcelStatusUpdateViewModel
            {
                ParcelID = Convert.ToInt32(row["ParcelID"]),
                TrackingNumber = row["TrackingNumber"].ToString(),
                SenderName = row["SenderName"].ToString(),
                ReceiverName = row["ReceiverName"].ToString(),
                CurrentStatus = row["CurrentStatus"] == DBNull.Value ? "Registered" : row["CurrentStatus"].ToString()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(ParcelStatusUpdateViewModel model)
        {
            var redirect = AuthHelper.RequireLogin(Session);
            if (redirect != null) return redirect;

            if (!ModelState.IsValid)
                return View(model);

            var userId = AuthHelper.GetUserId(Session);

            const string sql = @"
                INSERT INTO ParcelStatusLog (ParcelID, Status, Location, Remarks, UpdatedAt, UpdatedBy)
                VALUES (@ParcelID, @Status, @Location, @Remarks, GETDATE(), @UpdatedBy)";

            DBHelper.ExecuteNonQuery(sql,
                new SqlParameter("@ParcelID", model.ParcelID),
                new SqlParameter("@Status", model.Status),
                new SqlParameter("@Location", model.Location ?? ""),
                new SqlParameter("@Remarks", (object)model.Remarks ?? DBNull.Value),
                new SqlParameter("@UpdatedBy", userId));

            if (model.Status == "Delivered")
            {
                UpdateDeliveryOutcome(model.ParcelID);
            }

            TempData["Success"] = "Parcel status updated successfully.";
            return RedirectToAction("Index");
        }

        public ActionResult Track(string trackingNumber)
        {
            var model = new TrackResultViewModel { TrackingNumber = trackingNumber };

            if (string.IsNullOrWhiteSpace(trackingNumber))
                return View(model);

            const string parcelSql = @"
                SELECT p.ParcelID, p.TrackingNumber, p.WeightKG, p.Description, p.Charges, p.RegisteredAt,
                    s.FullName AS SenderName, r.FullName AS ReceiverName,
                    (SELECT TOP 1 Status FROM ParcelStatusLog WHERE ParcelID = p.ParcelID ORDER BY UpdatedAt DESC) AS CurrentStatus,
                    (SELECT TOP 1 Location FROM ParcelStatusLog WHERE ParcelID = p.ParcelID ORDER BY UpdatedAt DESC) AS CurrentLocation
                FROM Parcels p
                INNER JOIN Customers s ON p.SenderID = s.CustomerID
                INNER JOIN Customers r ON p.ReceiverID = r.CustomerID
                WHERE p.TrackingNumber = @TrackingNumber";

            var parcelTable = DBHelper.ExecuteQuery(parcelSql,
                new SqlParameter("@TrackingNumber", trackingNumber.Trim()));

            if (parcelTable.Rows.Count == 0)
            {
                model.ErrorMessage = "No parcel found with that tracking number.";
                return View(model);
            }

            var row = parcelTable.Rows[0];
            model.Parcel = new Parcel
            {
                ParcelID = Convert.ToInt32(row["ParcelID"]),
                TrackingNumber = row["TrackingNumber"].ToString(),
                WeightKG = Convert.ToDecimal(row["WeightKG"]),
                Description = row["Description"] == DBNull.Value ? "" : row["Description"].ToString(),
                Charges = Convert.ToDecimal(row["Charges"]),
                RegisteredAt = Convert.ToDateTime(row["RegisteredAt"]),
                SenderName = row["SenderName"].ToString(),
                ReceiverName = row["ReceiverName"].ToString(),
                CurrentStatus = row["CurrentStatus"] == DBNull.Value ? "Registered" : row["CurrentStatus"].ToString(),
                CurrentLocation = row["CurrentLocation"] == DBNull.Value ? "" : row["CurrentLocation"].ToString()
            };

            const string logSql = @"
                SELECT l.LogID, l.ParcelID, l.Status, l.Location, l.Remarks, l.UpdatedAt,
                    u.FullName AS UpdatedByName
                FROM ParcelStatusLog l
                LEFT JOIN Users u ON l.UpdatedBy = u.UserID
                WHERE l.ParcelID = @ParcelID
                ORDER BY l.UpdatedAt ASC";

            var logTable = DBHelper.ExecuteQuery(logSql,
                new SqlParameter("@ParcelID", model.Parcel.ParcelID));

            model.StatusHistory = new List<ParcelStatusLog>();
            foreach (DataRow logRow in logTable.Rows)
            {
                model.StatusHistory.Add(new ParcelStatusLog
                {
                    LogID = Convert.ToInt32(logRow["LogID"]),
                    ParcelID = Convert.ToInt32(logRow["ParcelID"]),
                    Status = logRow["Status"].ToString(),
                    Location = logRow["Location"].ToString(),
                    Remarks = logRow["Remarks"] == DBNull.Value ? "" : logRow["Remarks"].ToString(),
                    UpdatedAt = Convert.ToDateTime(logRow["UpdatedAt"]),
                    UpdatedByName = logRow["UpdatedByName"] == DBNull.Value ? "System" : logRow["UpdatedByName"].ToString()
                });
            }

            return View(model);
        }

        private static string GenerateTrackingNumber()
        {
            var random = new Random();
            return "PKT" + DateTime.Now.ToString("yyyyMMdd") + random.Next(1000, 9999);
        }

        private static List<Customer> GetCustomerList()
        {
            const string sql = "SELECT CustomerID, FullName FROM Customers ORDER BY FullName";
            var table = DBHelper.ExecuteQuery(sql);
            var list = new List<Customer>();
            foreach (DataRow row in table.Rows)
            {
                list.Add(new Customer
                {
                    CustomerID = Convert.ToInt32(row["CustomerID"]),
                    FullName = row["FullName"].ToString()
                });
            }
            return list;
        }

        private static List<Parcel> MapParcels(DataTable table)
        {
            var list = new List<Parcel>();
            foreach (DataRow row in table.Rows)
            {
                list.Add(new Parcel
                {
                    ParcelID = Convert.ToInt32(row["ParcelID"]),
                    TrackingNumber = row["TrackingNumber"].ToString(),
                    SenderName = row["SenderName"].ToString(),
                    ReceiverName = row["ReceiverName"].ToString(),
                    WeightKG = Convert.ToDecimal(row["WeightKG"]),
                    Charges = Convert.ToDecimal(row["Charges"]),
                    RegisteredAt = Convert.ToDateTime(row["RegisteredAt"]),
                    CurrentStatus = row["CurrentStatus"] == DBNull.Value ? "Registered" : row["CurrentStatus"].ToString(),
                    CurrentLocation = row["CurrentLocation"] == DBNull.Value ? "" : row["CurrentLocation"].ToString()
                });
            }
            return list;
        }

        private static void UpdateDeliveryOutcome(int parcelId)
        {
            const string sql = @"
                UPDATE Deliveries SET DeliveredAt = GETDATE(), Outcome = 'Delivered'
                WHERE DeliveryID = (SELECT TOP 1 DeliveryID FROM Deliveries WHERE ParcelID = @ParcelID ORDER BY AssignedAt DESC)";

            DBHelper.ExecuteNonQuery(sql, new SqlParameter("@ParcelID", parcelId));
        }
    }
}
