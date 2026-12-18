using Microsoft.AspNetCore.Html;

namespace Scandinavian_Food.Infrastructure
{
    /// <summary>Small view helpers: avatars, dates and inline SVG icons.</summary>
    public static class Ui
    {
        private static readonly string[] AvatarColors =
        {
            "#00205b", "#ba0c2f", "#2f6f4e", "#8a5a12", "#5b4b8a", "#2b6c8f", "#8c3b62", "#4f6b2a"
        };

        public const string DeletedUser = "(deleted user)";

        public static string DisplayName(string userName) =>
            string.IsNullOrWhiteSpace(userName) ? DeletedUser : userName;

        public static string Initial(string userName) =>
            string.IsNullOrWhiteSpace(userName) ? "?" : userName.Substring(0, 1);

        /// <summary>A stable colour per user name, so each user's avatar always looks the same.</summary>
        public static string AvatarColor(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                return "#8a959c";
            }
            int hash = 0;
            foreach (char c in userName)
            {
                hash = unchecked(hash * 31 + c);
            }
            return AvatarColors[(hash & 0x7fffffff) % AvatarColors.Length];
        }

        /// <summary>ISO-8601 UTC timestamp for a &lt;time datetime&gt; attribute (SQLite returns unspecified kinds).</summary>
        public static string IsoUtc(DateTime value) =>
            DateTime.SpecifyKind(value, DateTimeKind.Utc).ToString("yyyy-MM-ddTHH:mm:ssZ");

        /// <summary>Server-side fallback text; site.js replaces it with the reader's local time.</summary>
        public static string ShortDate(DateTime value) => value.ToString("MMM d, yyyy");

        public static IHtmlContent Icon(string name)
        {
            string path = name switch
            {
                "star" => "<path d=\"M12 2.5l2.9 6 6.6.9-4.8 4.6 1.2 6.5L12 17.4l-5.9 3.1 1.2-6.5L2.5 9.4l6.6-.9z\" fill=\"currentColor\" stroke=\"none\"/>",
                "reply" => "<path d=\"M9 14L4 9l5-5\"/><path d=\"M4 9h10.5a5.5 5.5 0 010 11H11\"/>",
                "chat" => "<path d=\"M21 12a8 8 0 01-11.6 7.1L4 20.5l1.4-4.9A8 8 0 1121 12z\"/>",
                "quiz" => "<circle cx=\"12\" cy=\"12\" r=\"9\"/><path d=\"M9.5 9.5a2.5 2.5 0 114 2c-.9.6-1.5 1.1-1.5 2.2\"/><path d=\"M12 17h.01\"/>",
                "shield" => "<path d=\"M12 3l8 3v6c0 4.5-3.4 8.3-8 9-4.6-.7-8-4.5-8-9V6z\"/><path d=\"M9 12l2 2 4-4\"/>",
                "check" => "<path d=\"M5 12.5l4.5 4.5L19 7.5\"/>",
                "x" => "<path d=\"M6 6l12 12M18 6L6 18\"/>",
                "info" => "<circle cx=\"12\" cy=\"12\" r=\"9\"/><path d=\"M12 11v5M12 8h.01\"/>",
                "alert" => "<path d=\"M12 3l9.5 16.5h-19z\"/><path d=\"M12 10v4M12 17h.01\"/>",
                "arrow-right" => "<path d=\"M5 12h14M13 6l6 6-6 6\"/>",
                "menu" => "<path d=\"M4 7h16M4 12h16M4 17h16\"/>",
                "edit" => "<path d=\"M4 20h4L19 9l-4-4L4 16z\"/><path d=\"M13.5 6.5l4 4\"/>",
                "trash" => "<path d=\"M4 7h16M10 11v6M14 11v6M6 7l1 13h10l1-13M9 7V4h6v3\"/>",
                "plus" => "<path d=\"M12 5v14M5 12h14\"/>",
                "logout" => "<path d=\"M15 4h3a2 2 0 012 2v12a2 2 0 01-2 2h-3\"/><path d=\"M10 17l-5-5 5-5M5 12h11\"/>",
                "refresh" => "<path d=\"M20 11a8 8 0 10-2.3 5.7\"/><path d=\"M20 4v7h-7\"/>",
                _ => ""
            };
            return new HtmlString(
                "<svg viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"1.8\" " +
                "stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\">" + path + "</svg>");
        }

        /// <summary>The site logo: the Norwegian flag's Nordic cross, red with a white-edged blue cross.</summary>
        public static IHtmlContent BrandMark(string cssClass = "brand-mark") => new HtmlString(
            $"<svg class=\"{cssClass}\" viewBox=\"0 0 32 32\" aria-hidden=\"true\">" +
            "<rect width=\"32\" height=\"32\" rx=\"8\" fill=\"#ba0c2f\"/>" +
            "<path d=\"M9 0h7v32H9zM0 12.5h32v7H0z\" fill=\"#ffffff\"/>" +
            "<path d=\"M10.75 0h3.5v32h-3.5zM0 14.25h32v3.5H0z\" fill=\"#00205b\"/>" +
            "</svg>");
    }
}
