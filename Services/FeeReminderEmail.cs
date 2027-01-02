using System.Globalization;
using System.Net;
using System.Text;
using HSMS.API.BO;

namespace HSMS.API.Services
{
    // The fee reminder as an email, in the same design as the receipt
    public static class FeeReminderEmail
    {
        public static string Build(
            SchoolBO school, string? studentName, string? classLabel, List<FeeReminderItemBO> items, DateTime today)
        {
            string address = string.Join(", ", new[] { school.Address, school.City, school.State, school.PinCode }
                .Where(part => !string.IsNullOrWhiteSpace(part)));
            string contact = string.Join(", ", new[] { school.Phone, school.ContactEmail }
                .Where(part => !string.IsNullOrWhiteSpace(part)));
            string student = Text(studentName) + (string.IsNullOrWhiteSpace(classLabel) ? "" : $" ({Text(classLabel)})");

            var html = new StringBuilder();
            html.Append("<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" style=\"background:#f3f1ef;padding:24px 12px;font-family:Segoe UI,Arial,sans-serif;color:#3f3532\"><tr><td align=\"center\">");
            html.Append("<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" style=\"max-width:560px;background:#ffffff;border-radius:14px\">");

            html.Append("<tr><td style=\"padding:24px 28px 18px;border-bottom:3px solid #3f3532\">");
            html.Append($"<div style=\"font-size:21px;font-weight:700\">{Text(ReceiptEmail.SchoolName(school))}</div>");
            if (address != "") html.Append($"<div style=\"font-size:13px;color:#6f6460\">{Text(address)}</div>");
            if (contact != "") html.Append($"<div style=\"font-size:13px;color:#6f6460\">{Text(contact)}</div>");
            html.Append("</td></tr>");

            html.Append("<tr><td style=\"padding:22px 28px 6px;font-size:15px\">");
            html.Append($"Dear Parent,<br><br>This is a reminder about the school fees of <b>{student}</b>.");
            html.Append($"<div style=\"font-size:34px;font-weight:700;padding:14px 0 0\">{ReceiptEmail.Money(items.Sum(item => item.Amount))}</div>");
            html.Append("<div style=\"font-size:13px;color:#6f6460\">still to pay</div></td></tr>");

            html.Append("<tr><td style=\"padding:14px 28px 6px\"><table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" style=\"font-size:14px\">");
            foreach (var item in items)
            {
                string due = "";
                if (item.DueDate.HasValue)
                {
                    bool late = item.DueDate.Value.Date < today;
                    string date = item.DueDate.Value.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
                    due = $"<div style=\"font-size:13px;color:{(late ? "#b42318" : "#6f6460")}\">{(late ? "Was due on" : "Due on")} {date}</div>";
                }
                html.Append($"<tr><td style=\"padding:10px 0;border-top:1px solid #ebe8e6\"><b>{Text(item.FeeName ?? "School fee")}</b>{due}</td>");
                html.Append($"<td align=\"right\" valign=\"top\" style=\"padding:10px 0;border-top:1px solid #ebe8e6;font-weight:600\">{ReceiptEmail.Money(item.Amount)}</td></tr>");
            }
            html.Append("</table></td></tr>");

            html.Append("<tr><td style=\"padding:10px 28px 24px;font-size:14px\">Please pay at the school office, or log in and open Fees. If you have already paid, please ignore this email.</td></tr>");
            html.Append("</table></td></tr></table>");
            return html.ToString();
        }

        private static string Text(string? value) => WebUtility.HtmlEncode(value ?? "");
    }
}
