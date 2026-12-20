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

        public MarksController(MarksRepository marksRepository)
        {
            _marksRepository = marksRepository;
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
            var result = _marksRepository.DeleteMarks(marksId, LoginID);
            return new JsonResult(new { result = result });
        }
    }
}