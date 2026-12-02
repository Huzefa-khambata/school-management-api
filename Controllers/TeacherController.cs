
using HSMS.API.Repository;
using HSMS.API.BO;
using Microsoft.AspNetCore.Mvc;
using System;

namespace HSMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeacherController : ControllerBase
    {
        private readonly TeacherRepository _teacherRepository;

        public TeacherController(TeacherRepository teacherRepository)
        {
            _teacherRepository = teacherRepository;
        }

        [HttpGet]
        [Route("GetTeacherList")]
        public JsonResult GetTeacherList()
        {
            var result = _teacherRepository.GetTeacherList();

            return new JsonResult(new { result = result });
        }

        [HttpPost]
        [Route("AddTeacher")]
        public JsonResult AddTeacher(TeacherBO Data)
        {
            int LoginID = Int32.Parse(HttpContext.User.Identity.Name);

            Data.CreatedBy = LoginID;

            var result = _teacherRepository.AddTeacher(Data);

            return new JsonResult(new { result = result });
        }

        [HttpPut]
        [Route("EditTeacher")]
        public JsonResult EditTeacher(TeacherBO Data)
        {
            int LoginID = Int32.Parse(HttpContext.User.Identity.Name);

            Data.LmodBy = LoginID;

            var result = _teacherRepository.EditTeacher(Data);

            return new JsonResult(new { result = result });
        }

        [HttpDelete]
        [Route("DeleteTeacher/{teacherId:int}")]
        public JsonResult DeleteTeacher(int teacherId)
        {
            int LoginID = Int32.Parse(HttpContext.User.Identity.Name);

            var result = _teacherRepository.DeleteTeacher(
                teacherId,
                LoginID
            );

            return new JsonResult(new { result = result });
        }
    }
}
