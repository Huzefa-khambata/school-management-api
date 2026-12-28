namespace HSMS.API.Services
{
    // One fee that still has something left to pay
    public class OpenFee
    {
        public int FeeId { get; set; }
        public string FeeHead { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public int Balance { get; set; }
        public int LateFee { get; set; }
    }

    public class FeePart
    {
        public int FeeId { get; set; }
        public string FeeHead { get; set; } = string.Empty;
        public int Amount { get; set; }
    }

    // Works out what a student owes and which fees a payment goes to.
    // The same rules as feeData.js, feeHeads.js and feePayment.js in the UI: change them together.
    public static class FeeAllocator
    {
        private const int LateFixed = 100;
        private const int LatePercent = 2;
        private const int LateMax = 2000;

        // details is what StudentRepository.GetMyDetails returns
        public static List<OpenFee> GetOpenFees(Dictionary<string, object?> details, DateTime today)
        {
            List<OpenFee> open = new List<OpenFee>();
            var structures = Rows(details, "structures");
            var payments = Rows(details, "payments");
            var discounts = Rows(details, "discounts");

            foreach (var fee in Rows(details, "fees"))
            {
                int feeId = Number(fee, "feeId");
                var ownPayments = payments.Where(row => Number(row, "feeId") == feeId).ToList();
                var ownDiscounts = discounts.Where(row => Number(row, "feeId") == feeId).ToList();

                var heads = structures.Where(row =>
                    Same(Text(row, "className"), Text(fee, "className")) &&
                    (Text(row, "sectionName") == "" || Text(fee, "sectionName") == "" ||
                     Same(Text(row, "sectionName"), Text(fee, "sectionName")))).ToList();

                if (heads.Count == 0)
                {
                    // approving a discount already lowered this total
                    Add(open, feeId, "School fee", Date(fee, "dueDate"),
                        Number(fee, "totalFee") - ownPayments.Sum(row => Number(row, "amount")), today);
                    continue;
                }

                foreach (var head in heads)
                {
                    string name = Text(head, "feeHead");
                    int amount = Math.Max(
                        Number(head, "amount") -
                        ownDiscounts.Where(row => Same(Text(row, "feeHead"), name)).Sum(row => Number(row, "amount")), 0);
                    int paid = ownPayments.Where(row => Same(Text(row, "feeHead"), name)).Sum(row => Number(row, "amount"));
                    Add(open, feeId, name == "" ? "Fee" : name,
                        Date(head, "dueDate") ?? Date(fee, "dueDate"), amount - paid, today);
                }
            }

            // the oldest fee is paid first; fees without a date come last
            return open.OrderBy(fee => fee.DueDate ?? DateTime.MaxValue).ToList();
        }

        public static int Total(List<OpenFee> open) => open.Sum(fee => fee.Balance + fee.LateFee);

        // Left is what could not be placed. A late fee can't be skipped by paying only the
        // fee itself, so until a late fee is covered one rupee of that fee stays open.
        public static (List<FeePart> Parts, int Left) Allocate(List<OpenFee> open, int amount)
        {
            List<FeePart> parts = new List<FeePart>();
            int left = amount;

            foreach (OpenFee fee in open)
            {
                int due = fee.Balance + fee.LateFee;
                int part = left >= due ? due : Math.Min(left, fee.LateFee > 0 ? fee.Balance - 1 : fee.Balance);
                if (part <= 0) continue;
                parts.Add(new FeePart { FeeId = fee.FeeId, FeeHead = fee.FeeHead, Amount = part });
                left -= part;
            }

            return (parts, left);
        }

        private static void Add(List<OpenFee> open, int feeId, string name, DateTime? dueDate, int balance, DateTime today)
        {
            if (balance <= 0) return;
            bool late = dueDate.HasValue && dueDate.Value.Date < today.Date;
            decimal fine = LateFixed + balance * LatePercent / 100m;
            open.Add(new OpenFee
            {
                FeeId = feeId,
                FeeHead = name,
                DueDate = dueDate?.Date,
                Balance = balance,
                LateFee = late ? Math.Min((int)Math.Round(fine, MidpointRounding.AwayFromZero), LateMax) : 0
            });
        }

        private static List<Dictionary<string, object?>> Rows(Dictionary<string, object?> details, string name) =>
            details[name] as List<Dictionary<string, object?>> ?? new List<Dictionary<string, object?>>();

        private static int Number(Dictionary<string, object?> row, string name) =>
            row[name] == null ? 0 : Convert.ToInt32(row[name]);

        private static string Text(Dictionary<string, object?> row, string name) =>
            row[name]?.ToString()?.Trim() ?? string.Empty;

        private static DateTime? Date(Dictionary<string, object?> row, string name) =>
            row[name] == null ? null : Convert.ToDateTime(row[name]);

        private static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
    }
}
