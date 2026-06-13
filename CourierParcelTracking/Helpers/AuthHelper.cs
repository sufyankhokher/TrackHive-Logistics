using System.Web;
using System.Web.Mvc;

namespace CourierParcelTracking.Helpers
{
    public static class AuthHelper
    {
        public static bool IsLoggedIn(HttpSessionStateBase session)
        {
            return session["UserID"] != null;
        }

        public static ActionResult RequireLogin(HttpSessionStateBase session)
        {
            if (!IsLoggedIn(session))
                return new RedirectResult("/Account/Login");
            return null;
        }

        public static int GetUserId(HttpSessionStateBase session)
        {
            return (int)session["UserID"];
        }
    }
}
