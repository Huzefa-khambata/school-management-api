namespace HSMS.API.BO
{
    // The user ID and password a student or parent signs in with
    public class StudentLoginBO
    {
        public int StudentId { get; set; }
        public string? UserId { get; set; }
        public string? Password { get; set; }
        public string? Status { get; set; }
        public DateTime? LastLogin { get; set; }
        public string? LmodBy { get; set; }
    }
}
