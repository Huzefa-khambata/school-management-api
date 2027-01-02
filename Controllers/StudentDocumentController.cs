using HSMS.API.BO;
using HSMS.API.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HSMS.API.Controllers
{
    // Birth certificate, Aadhaar card and so on. Private, so only for the office.
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class StudentDocumentController : ControllerBase
    {
        private const int MaxSize = 5 * 1024 * 1024;

        private readonly StudentDocumentRepository _documentRepository;

        public StudentDocumentController(StudentDocumentRepository documentRepository)
        {
            _documentRepository = documentRepository;
        }

        // GET DOCUMENT LIST
        [HttpGet]
        [Route("GetDocumentList/{studentId:int}")]
        public JsonResult GetDocumentList(int studentId)
        {
            var result = _documentRepository.GetDocumentList(studentId);
            return new JsonResult(new { result = result });
        }

        // GET DOCUMENT - the file itself
        [HttpGet]
        [Route("GetDocument/{documentId:int}")]
        public IActionResult GetDocument(int documentId)
        {
            var document = _documentRepository.GetDocument(documentId);
            if (document?.FileData == null) return NotFound(new { message = "This document was deleted." });

            Response.Headers["X-Content-Type-Options"] = "nosniff";
            Response.Headers["Cache-Control"] = "no-store";
            return File(document.FileData, document.ContentType!, document.FileName);
        }

        // ADD DOCUMENT
        [HttpPost]
        [Route("AddDocument")]
        [RequestSizeLimit(MaxSize + 100 * 1024)]
        public async Task<IActionResult> AddDocument([FromForm] AddStudentDocumentBO Data)
        {
            string? LoginID = HttpContext.User.Identity?.Name;

            if (Data.File == null || Data.File.Length == 0) return BadRequest(new { message = "Choose a file." });
            if (Data.File.Length > MaxSize) return BadRequest(new { message = "The file is larger than 5 MB." });

            using var stream = new MemoryStream();
            await Data.File.CopyToAsync(stream);
            byte[] file = stream.ToArray();

            string? contentType = TypeOf(file);
            if (contentType == null) return BadRequest(new { message = "Choose a PDF, JPG or PNG file." });

            string fileName = Path.GetFileName(Data.File.FileName.Replace('\\', '/'));
            string name = string.IsNullOrWhiteSpace(Data.DocumentName) ? fileName : Data.DocumentName.Trim();

            var result = _documentRepository.AddDocument(new StudentDocumentBO
            {
                StudentId = Data.StudentId,
                DocumentName = name.Length > 100 ? name[..100] : name,
                FileName = fileName.Length > 200 ? fileName[^200..] : fileName,
                ContentType = contentType,
                FileSize = file.Length,
                FileData = file,
                CreatedBy = LoginID
            });

            return Ok(new { result = result });
        }

        // DELETE DOCUMENT
        [HttpDelete]
        [Route("DeleteDocument/{documentId:int}")]
        public IActionResult DeleteDocument(int documentId)
        {
            _documentRepository.DeleteDocument(documentId);
            return Ok(new { result = true });
        }

        // Looks inside the file, because anyone can rename a file to .pdf
        private static string? TypeOf(byte[] file)
        {
            if (file.AsSpan().StartsWith("%PDF-"u8)) return "application/pdf";
            if (file.AsSpan().StartsWith(new byte[] { 0xFF, 0xD8, 0xFF })) return "image/jpeg";
            if (file.AsSpan().StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47 })) return "image/png";
            return null;
        }
    }
}
