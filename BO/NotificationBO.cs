namespace HSMS.API.BO
{
    public class NotificationBO
    {
        public int NotificationId { get; set; }
        public int? StudentId { get; set; }
        public string Channel { get; set; }
        public string NotificationType { get; set; }
        public string Recipient { get; set; }
        public string Status { get; set; }
        public string ProviderMessageId { get; set; }
        public string ErrorMessage { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
    }

    public class SendReceiptBO
    {
        public int StudentId { get; set; }
        public decimal Amount { get; set; }
        public string? FeeName { get; set; }
        public string? ReceiptNo { get; set; }
    }
    public class ExamNoticeBO
    {
        public string? ExamName { get; set; }
        public string? ExamType { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? MaxMarks { get; set; }
        public List<string>? ClassNames { get; set; }
    }
}