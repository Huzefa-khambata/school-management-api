namespace HSMS.API.BO
{
    // The school's own name and address, for receipts
    public class SchoolBO
    {
        public string? SchoolName { get; set; }
        public string? AffiliationCode { get; set; }
        public string? ContactEmail { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PinCode { get; set; }
        public string? LogoUrl { get; set; }
    }
}
