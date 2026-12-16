
using HSMS.API.BO;
using HSMS.API.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace HSMS.API.Controllers
{
<<<<<<< HEAD
<<<<<<< HEAD
    [Authorize]
=======
    [Authorize(Roles = "Admin,HOD")]
>>>>>>> 5539c69 (Update authorization in controllers)
=======
    [Authorize(Roles = "Admin,HOD,Teacher")]
>>>>>>> c1f3672 (Push latest local API changes)
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly StudentRepository _studentRepository;

        public StudentController(StudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        // GET STUDENT LIST - Admin and HOD/Principal can view
        [HttpGet]
        [Route("GetStudentList")]
        [Authorize(Roles = "Admin,HOD")]
        public JsonResult GetStudentList()
        {
            string LoginID = HttpContext.User.Identity.Name;
            var result = _studentRepository.GetStudentList();
            return new JsonResult(new { result = result });
        }

        // ADD STUDENT - Admin only
        [HttpPost]
        [Route("AddStudent")]
        [Authorize(Roles = "Admin")]
        public JsonResult AddStudent(StudentBO Data)
        {
            string LoginID = HttpContext.User.Identity.Name;
            Data.CreatedBy = LoginID;
            var result = _studentRepository.AddStudent(Data);
            return new JsonResult(new { result = result });
        }

        // UPDATE STUDENT - Admin only
        [HttpPost]
        [Route("UpdateStudent")]
        [Authorize(Roles = "Admin")]
        public JsonResult UpdateStudent(StudentBO Data)
        {
            string LoginID = HttpContext.User.Identity.Name;
            Data.LmodBy = LoginID;
            _studentRepository.UpdateStudent(Data);
            return new JsonResult(new { result = 1 });
        }

        // DELETE STUDENT - Admin only
        [HttpPost]
        [Route("DeleteStudent")]
        [Authorize(Roles = "Admin")]
        public JsonResult DeleteStudent(StudentBO Data)
        {
            string LoginID = HttpContext.User.Identity.Name;
            _studentRepository.DeleteStudent(Data.StudentId, LoginID);
            return new JsonResult(new { result = 1 });
        }
    }
}
