namespace HSMS.API.BO
{
    // One file kept for a student, such as a birth certificate
    public class StudentDocumentBO
    {
        public int DocumentId { get; set; }
        public int StudentId { get; set; }
        public string? DocumentName { get; set; }
        public string? FileName { get; set; }
        public string? ContentType { get; set; }
        public int FileSize { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }

        // only read when the file is opened, never for the list
        [System.Text.Json.Serialization.JsonIgnore]
        public byte[]? FileData { get; set; }
    }

    // What the upload sends
    public class AddStudentDocumentBO
    {
        public int StudentId { get; set; }
        public string? DocumentName { get; set; }
        public IFormFile? File { get; set; }
    }
}
