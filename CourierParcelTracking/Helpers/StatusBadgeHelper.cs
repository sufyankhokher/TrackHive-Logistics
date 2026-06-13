using System.Web;

namespace CourierParcelTracking.Helpers
{
    public static class StatusBadgeHelper
    {
        public static IHtmlString RenderBadge(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                status = "Unknown";

            var cssClass = "badge-registered";
            var normalized = status.Trim();

            if (normalized.Equals("In Transit", System.StringComparison.OrdinalIgnoreCase))
                cssClass = "badge-transit";
            else if (normalized.Equals("Out for Delivery", System.StringComparison.OrdinalIgnoreCase))
                cssClass = "badge-out";
            else if (normalized.Equals("Delivered", System.StringComparison.OrdinalIgnoreCase))
                cssClass = "badge-delivered";
            else if (normalized.Equals("Failed", System.StringComparison.OrdinalIgnoreCase) ||
                     normalized.Equals("Returned", System.StringComparison.OrdinalIgnoreCase))
                cssClass = "badge-failed";

            return new HtmlString($"<span class=\"status-badge {cssClass}\">{HttpUtility.HtmlEncode(normalized)}</span>");
        }
    }
}
