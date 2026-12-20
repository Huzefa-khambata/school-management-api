namespace HSMS.API.BO
{
    public class MarksBO
    {
        public int MarksId { get; set; }

        public int? StudentId { get; set; }
        public string? AdmissionNumber { get; set; }
        public string? StudentName { get; set; }
        public string? ClassName { get; set; }
        public string? SectionName { get; set; }

        public string? ExamCode { get; set; }
        public string? Subject { get; set; }
        public decimal? MarksObtained { get; set; }
        public int? MaxMarks { get; set; }

        public int? TeacherId { get; set; }

        public string? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string? LmodBy { get; set; }
        public DateTime? LmodOn { get; set; }
        public int? IsActive { get; set; }

        // Used only when saving a whole class at once (AddMarks)
        public List<MarkEntryBO>? Marks { get; set; }
    }

    public class MarkEntryBO
    {
        public int StudentId { get; set; }
        public decimal? MarksObtained { get; set; }
    }
}