using HSMS.API.BO;
using HSMS.API.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace HSMS.API.Controllers
{
    [Authorize]

    [ApiController]
    [Route("api/[controller]")]
    public class MarksController : ControllerBase
    {
        private readonly MarksRepository _marksRepository;
        private readonly ApprovalRepository _approvalRepository;

        public MarksController(MarksRepository marksRepository, ApprovalRepository approvalRepository)
        {
            _marksRepository = marksRepository;
            _approvalRepository = approvalRepository;
        }

        // Marks can't change while the HOD is checking the results, or once they are published
        private JsonResult? LockedMessage(string? examCode, int? marksId = null)
        {
            string status = _approvalRepository.GetResultStatus(examCode, marksId);
            if (status == string.Empty) return null;

            string message = status == "Approved"
                ? "These results are published, so the marks can't be changed."
                : "These results are waiting for approval, so the marks can't be changed.";
            return new JsonResult(new { message = message }) { StatusCode = 409 };
        }

        // GET MARKS LIST - Admin, HOD/Principal and Teacher can view
        [HttpGet]
        [Route("GetMarksList")]
        [Authorize(Roles = "Admin,HOD,Teacher")]
        public JsonResult GetMarksList(string? examCode = null, string? subject = null)
        {
            string LoginID = HttpContext.User.Identity.Name;
            var result = _marksRepository.GetMarksList(examCode, subject);
            return new JsonResult(new { result = result });
        }

        // ADD MARKS - Admin and Teacher (saves the whole class in one call)
        [HttpPost]
        [Route("SaveMarks")]
        [Authorize(Roles = "Admin,Teacher")]
        public JsonResult AddMarks(MarksBO Data)
        {
            string LoginID = HttpContext.User.Identity.Name;
            var locked = LockedMessage(Data.ExamCode);
            if (locked != null) return locked;
            Data.CreatedBy = LoginID;
            var result = _marksRepository.AddMarks(Data);
            return new JsonResult(new { result = result });
        }

        // EDIT MARKS - Admin and Teacher
        [HttpPut]
        [Route("EditMarks")]
        [Authorize(Roles = "Admin,Teacher")]
        public JsonResult EditMarks(MarksBO Data)
        {
            string LoginID = HttpContext.User.Identity.Name;
            var locked = LockedMessage(null, Data.MarksId);
            if (locked != null) return locked;
            Data.LmodBy = LoginID;
            var result = _marksRepository.EditMarks(Data);
            return new JsonResult(new { result = result });
        }

        // DELETE MARKS - Admin and Teacher
        [HttpDelete]
        [Route("DeleteMarks/{marksId:int}")]
        [Authorize(Roles = "Admin,Teacher")]
        public JsonResult DeleteMarks(int marksId)
        {
            string LoginID = HttpContext.User.Identity.Name;
            var locked = LockedMessage(null, marksId);
            if (locked != null) return locked;
            var result = _marksRepository.DeleteMarks(marksId, LoginID);
            return new JsonResult(new { result = result });
        }
    }
}