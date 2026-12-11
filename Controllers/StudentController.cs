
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
    public class StudentController : ControllerBase
    {
        private readonly StudentRepository _studentRepository;

        public StudentController(StudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        // GET STUDENT LIST
        [HttpGet]
        [Route("GetStudentList")]
        public JsonResult GetStudentList()
        {
            string LoginID = HttpContext.User.Identity.Name;

            var result = _studentRepository.GetStudentList();

            return new JsonResult(new { result = result });
        }

        // ADD STUDENT
        [HttpPost]
        [Route("AddStudent")]
        public JsonResult AddStudent(StudentBO Data)
        {
            string LoginID = HttpContext.User.Identity.Name;

            Data.CreatedBy = LoginID;

            var result = _studentRepository.AddStudent(Data);

            return new JsonResult(new { result = result });
        }

        // UPDATE STUDENT
        [HttpPost]
        [Route("UpdateStudent")]
        public JsonResult UpdateStudent(StudentBO Data)
        {
            string LoginID = HttpContext.User.Identity.Name;

            Data.LmodBy = LoginID;

            _studentRepository.UpdateStudent(Data);

            return new JsonResult(new { result = 1 });
        }

        // DELETE STUDENT
        [HttpPost]
        [Route("DeleteStudent")]
        public JsonResult DeleteStudent(StudentBO Data)
        {
            string LoginID = HttpContext.User.Identity.Name;

            _studentRepository.DeleteStudent(Data.StudentId, LoginID);

            return new JsonResult(new { result = 1 });
        }
    }
}
