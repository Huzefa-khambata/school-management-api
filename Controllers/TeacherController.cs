using HSMS.API.BO;
using HSMS.API.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace HSMS.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class TeacherController : ControllerBase
    {
        private readonly TeacherRepository _teacherRepository;

        public TeacherController(TeacherRepository teacherRepository)
        {
            _teacherRepository = teacherRepository;
        }

        // GET TEACHER LIST
        [HttpGet]
        [Route("GetTeacherList")]
        public JsonResult GetTeacherList()
        {
            string LoginID = HttpContext.User.Identity.Name;

            var result = _teacherRepository.GetTeacherList();

            return new JsonResult(new { result = result });
        }

        // ADD TEACHER
        [HttpPost]
        [Route("AddTeacher")]
        public JsonResult AddTeacher(TeacherBO Data)
        {
            string LoginID = HttpContext.User.Identity.Name;

            Data.CreatedBy = LoginID;

            var result = _teacherRepository.AddTeacher(Data);

            return new JsonResult(new { result = result });
        }

        // UPDATE TEACHER
        [HttpPut]
        [Route("EditTeacher")]
        public JsonResult EditTeacher(TeacherBO Data)
        {
            string LoginID = HttpContext.User.Identity.Name;

            Data.LmodBy = LoginID;

            var result = _teacherRepository.EditTeacher(Data);

            return new JsonResult(new { result = result });
        }

        // DELETE TEACHER
        [HttpDelete]
        [Route("DeleteTeacher/{teacherId:int}")]
        public JsonResult DeleteTeacher(int teacherId)
        {
            string LoginID = HttpContext.User.Identity.Name;

            var result = _teacherRepository.DeleteTeacher(
                teacherId,
                LoginID
            );

            return new JsonResult(new { result = result });
        }
    }
}