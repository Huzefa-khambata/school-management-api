namespace HSMS.API.BO
{
    // One request that the HOD approves or rejects
    public class ApprovalBO
    {
        public int ApprovalId { get; set; }
        public string? RequestType { get; set; } // Leave, Discount, TC, Result
        public string? Status { get; set; }      // Pending, Approved, Rejected, Withdrawn, Issued

        // Leave
        public int? TeacherId { get; set; }
        public string? TeacherName { get; set; }
        public string? EmployeeId { get; set; }
        public string? TeacherSubject { get; set; }
        public string? LeaveType { get; set; }

        // Leave: first and last day. TC: FromDate is the leaving date
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        // Discount and TC
        public int? StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? AdmissionNumber { get; set; }
        public string? ClassName { get; set; }
        public string? SectionName { get; set; }
        public string? FatherGuardianName { get; set; }
        public string? MotherName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public string? Nationality { get; set; }
        public int? FeeId { get; set; }
        public string? FeeHead { get; set; }
        public int? Amount { get; set; }
        public string? TcNumber { get; set; }
        public DateTime? IssuedOn { get; set; }

        // Result
        public string? ExamCode { get; set; }
        public string? ExamName { get; set; }
        public string? ExamType { get; set; }
        public int? MaxMarks { get; set; }

        public string? Reason { get; set; }
        public string? DecisionNote { get; set; }
        public string? DecidedBy { get; set; }
        public DateTime? DecidedOn { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
    }
}
