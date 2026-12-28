using System.Globalization;
using System.Net;
using System.Text;
using HSMS.API.BO;

namespace HSMS.API.Services
{
    // The fee receipt as an email. Tables and inline styles, because mail apps ignore the rest.
    public static class ReceiptEmail
    {
        private static readonly CultureInfo India = CreateIndia();

        public static string Build(
            SchoolBO school,
            string? studentName,
            string? admissionNumber,
            string? classLabel,
            string? receiptNo,
            DateTime date,
            IEnumerable<(string Name, decimal Amount)> lines,
            string? paymentMode = null,
            string? transactionNumber = null,
            decimal? balance = null)
        {
            var items = lines.ToList();
            string address = string.Join(", ", new[] { school.Address, school.City, school.State, school.PinCode }
                .Where(part => !string.IsNullOrWhiteSpace(part)));
            string contact = string.Join(", ", new[] { school.Phone, school.ContactEmail }
                .Where(part => !string.IsNullOrWhiteSpace(part)));

            var html = new StringBuilder();
            html.Append("<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" style=\"background:#f3f1ef;padding:24px 12px;font-family:Segoe UI,Arial,sans-serif;color:#3f3532\"><tr><td align=\"center\">");
            html.Append("<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" style=\"max-width:560px;background:#ffffff;border-radius:14px\">");

            html.Append("<tr><td style=\"padding:24px 28px 18px;border-bottom:3px solid #3f3532\">");
            html.Append($"<div style=\"font-size:21px;font-weight:700\">{Text(SchoolName(school))}</div>");
            if (address != "") html.Append($"<div style=\"font-size:13px;color:#6f6460\">{Text(address)}</div>");
            if (contact != "") html.Append($"<div style=\"font-size:13px;color:#6f6460\">{Text(contact)}</div>");
            html.Append("</td></tr>");

            html.Append("<tr><td style=\"padding:22px 28px 6px\">");
            html.Append("<div style=\"font-size:15px\">Dear Parent, we have received your payment. Thank you.</div>");
            html.Append($"<div style=\"font-size:34px;font-weight:700;padding:10px 0 2px\">{Money(items.Sum(item => item.Amount))}</div>");
            html.Append("<span style=\"display:inline-block;background:#78c6a0;border-radius:6px;padding:3px 10px;font-size:13px;font-weight:700\">Paid</span>");
            html.Append("</td></tr>");

            html.Append("<tr><td style=\"padding:14px 28px\"><table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" style=\"font-size:14px\">");
            foreach (var (label, value) in new (string, string?)[]
            {
                ("Receipt no.", receiptNo), ("Date", date.ToString("dd MMM yyyy", CultureInfo.InvariantCulture)),
                ("Student", studentName), ("Admission no.", admissionNumber), ("Class", classLabel),
                ("Paid by", paymentMode), ("Transaction no.", transactionNumber)
            })
            {
                if (string.IsNullOrWhiteSpace(value)) continue;
                html.Append($"<tr><td style=\"padding:4px 0;color:#6f6460;width:130px\">{label}</td><td style=\"padding:4px 0;font-weight:600\">{Text(value)}</td></tr>");
            }
            html.Append("</table></td></tr>");

            html.Append("<tr><td style=\"padding:4px 28px 20px\"><table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" style=\"font-size:14px\">");
            foreach (var item in items) html.Append(Row(item.Name, Money(item.Amount), "border-top:1px solid #ebe8e6"));
            html.Append(Row("Total paid", Money(items.Sum(item => item.Amount)), "border-top:2px solid #3f3532;font-weight:700"));
            if (balance.HasValue)
            {
                html.Append(Row("Left to pay now", Money(Math.Max(balance.Value, 0)), "color:#6f6460"));
            }
            html.Append("</table></td></tr>");

            html.Append("<tr><td style=\"padding:16px 28px 22px;border-top:1px solid #ebe8e6;font-size:12px;color:#6f6460\">");
            html.Append("This receipt was made by computer and needs no signature. For a copy to print, log in and open Fees.");
            html.Append("</td></tr></table></td></tr></table>");
            return html.ToString();
        }

        public static string SchoolName(SchoolBO school) =>
            string.IsNullOrWhiteSpace(school.SchoolName) ? "Your school" : school.SchoolName;

        // The same number the UI prints: see receiptLabel in feeReceiptPrint.js
        public static string ReceiptNumber(int paymentId) => $"R-{paymentId:D5}";

        private static string Row(string label, string value, string style) =>
            $"<tr><td style=\"padding:9px 0;{style}\">{Text(label)}</td><td align=\"right\" style=\"padding:9px 0;{style}\">{value}</td></tr>";

        private static string Text(string? value) => WebUtility.HtmlEncode(value ?? "");

        private static string Money(decimal amount) =>
            "&#8377;" + amount.ToString(amount == decimal.Truncate(amount) ? "N0" : "N2", India);

        // 1,25,000 and not 125,000, on any server
        private static CultureInfo CreateIndia()
        {
            var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
            culture.NumberFormat.NumberGroupSizes = new[] { 3, 2 };
            return culture;
        }
    }
}
