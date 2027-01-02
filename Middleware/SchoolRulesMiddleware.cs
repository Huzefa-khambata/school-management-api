using HSMS.API.Repository;

namespace HSMS.API.Middleware
{
    // Applies the admin's switches to every request, also for someone who is already logged in.
    // The admin is never stopped, so the school can always be opened again.
    public class SchoolRulesMiddleware
    {
        private static readonly string[] MarksPaths = { "/api/marks/savemarks", "/api/marks/editmarks", "/api/marks/deletemarks" };
        private static readonly string[] AttendancePaths = { "/api/attendance/addattendance", "/api/attendance/updateattendance", "/api/attendance/deleteattendance" };

        // a parent can have paid just before the login was closed, and that payment must be recorded
        private const string ConfirmPath = "/api/onlinepayment/confirmpayments";

        private readonly RequestDelegate _next;

        public SchoolRulesMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, SchoolSettingRepository settings)
        {
            string path = (context.Request.Path.Value ?? string.Empty).ToLowerInvariant();
            var user = context.User;

            if (user.Identity?.IsAuthenticated == true && !user.IsInRole("Admin") && !path.StartsWith(ConfirmPath))
            {
                string? role = new[] { "Teacher", "HOD", "Student" }.FirstOrDefault(user.IsInRole);

                string? closed = ClosedMessage(role, settings);
                if (closed != null)
                {
                    await Refuse(context, closed, "LoginClosed");
                    return;
                }

                if (role == "Teacher" && MarksPaths.Any(path.StartsWith) && !settings.IsOn("TeacherMarks"))
                {
                    await Refuse(context, "The school office has closed marks entry.", "Closed");
                    return;
                }

                if (role == "Teacher" && AttendancePaths.Any(path.StartsWith) && !settings.IsOn("TeacherAttendance"))
                {
                    await Refuse(context, "The school office has closed attendance marking.", "Closed");
                    return;
                }

                if (path.StartsWith("/api/onlinepayment/startpayment") && !settings.IsOn("OnlinePayment"))
                {
                    await Refuse(context, "Online payment is closed. Please pay at the school office.", "Closed");
                    return;
                }
            }

            await _next(context);
        }

        // Also used when someone logs in
        public static string? ClosedMessage(string? role, SchoolSettingRepository settings) => role switch
        {
            "Teacher" when !settings.IsOn("TeacherLogin") => "Teacher login is closed. Please contact the school office.",
            "HOD" when !settings.IsOn("PrincipalLogin") => "Principal login is closed. Please contact the school office.",
            "Student" when !settings.IsOn("ParentLogin") => "Parent login is closed. Please contact the school office.",
            _ => null
        };

        private static async Task Refuse(HttpContext context, string message, string code)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new { message = message, code = code });
        }
    }
}
