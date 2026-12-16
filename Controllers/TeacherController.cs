using HSMS.API.BO;
using HSMS.API.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace HSMS.API.Controllers
{
<<<<<<< HEAD

    [Authorize]

    [Authorize(Roles = "Admin,HOD")]
=======
    [Authorize(Roles = "Admin,HOD,Teacher")]
>>>>>>> c1f3672 (Push latest local API changes)
    [ApiController]
    [Route("api/[controller]")]
    public class TeacherController : ControllerBase
    {
        private readonly TeacherRepository _teacherRepository;

        public TeacherController(TeacherRepository teacherRepository)
        {
            _teacherRepository = teacherRepository;
        }

        // GET TEACHER LIST - Admin and HOD/Principal can view
        [HttpGet]
        [Route("GetTeacherList")]
        [Authorize(Roles = "Admin,HOD")]
        public JsonResult GetTeacherList()
        {
            string LoginID = HttpContext.User.Identity.Name;
            var result = _teacherRepository.GetTeacherList();
            return new JsonResult(new { result = result });
        }

        // ADD TEACHER - Admin only
        [HttpPost]
        [Route("AddTeacher")]
        [Authorize(Roles = "Admin")]
        public JsonResult AddTeacher(TeacherBO Data)
        {
            string LoginID = HttpContext.User.Identity.Name;
            Data.CreatedBy = LoginID;
            var result = _teacherRepository.AddTeacher(Data);
            return new JsonResult(new { result = result });
        }

        // UPDATE TEACHER - Admin only
        [HttpPut]
        [Route("EditTeacher")]
        [Authorize(Roles = "Admin")]
        public JsonResult EditTeacher(TeacherBO Data)
        {
            string LoginID = HttpContext.User.Identity.Name;
            Data.LmodBy = LoginID;
            var result = _teacherRepository.EditTeacher(Data);
            return new JsonResult(new { result = result });
        }

        // DELETE TEACHER - Admin only
        [HttpDelete]
        [Route("DeleteTeacher/{teacherId:int}")]
        [Authorize(Roles = "Admin")]
        public JsonResult DeleteTeacher(int teacherId)
        {
            string LoginID = HttpContext.User.Identity.Name;
            var result = _teacherRepository.DeleteTeacher(teacherId, LoginID);
            return new JsonResult(new { result = result });
        }
    }
}
