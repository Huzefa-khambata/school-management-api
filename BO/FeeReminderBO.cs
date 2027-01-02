namespace HSMS.API.BO
{
    // The fees that the office chose to remind a parent about
    public class FeeReminderBO
    {
        public int StudentId { get; set; }
        public List<FeeReminderItemBO>? Items { get; set; }
    }

    public class FeeReminderItemBO
    {
        public string? FeeName { get; set; }
        public decimal Amount { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
