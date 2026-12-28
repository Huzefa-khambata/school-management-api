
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
        [Authorize(Roles = "Admin,HOD,Teacher")]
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

            // The student is saved already, so a problem here is reported and not thrown:
            // otherwise the admin would add the same student again
            string? warning = null;
            try
            {
                _studentRepository.AddStudentFee(result);
            }
            catch (ApplicationException exception)
            {
                Console.WriteLine(exception.Message);
                warning = "The student was added, but the fee record was not created.";
            }

            return new JsonResult(new { result = result, warning = warning });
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

        // GET STUDENT LOGIN - Admin only. The password is never part of it
        [HttpGet]
        [Route("GetStudentLogin")]
        [Authorize(Roles = "Admin")]
        public JsonResult GetStudentLogin(int studentId)
        {
            var result = _studentRepository.GetStudentLogin(studentId);
            return new JsonResult(new { result = result });
        }

        // SAVE STUDENT LOGIN - Admin only. An empty password keeps the current one
        [HttpPost]
        [Route("SaveStudentLogin")]
        [Authorize(Roles = "Admin")]
        public IActionResult SaveStudentLogin(StudentLoginBO Data, [FromServices] UserRepository userRepository)
        {
            string LoginID = HttpContext.User.Identity!.Name!;
            Data.UserId = Data.UserId?.Trim();
            Data.LmodBy = LoginID;

            string? message = _studentRepository.SaveStudentLogin(Data);
            if (message != null) return BadRequest(new { message = message });

            // also keeps the copy that the Admin can view, as for every other user
            userRepository.SetPassword(Data.UserId, Data.Password, LoginID);
            return Ok(new { result = Data.UserId });
        }

        // GET MY DETAILS - a Student sees only their own record.
        // The admission number comes from the token, never from the request
        [HttpGet]
        [Route("GetMyDetails")]
        [Authorize(Roles = "Student")]
        public IActionResult GetMyDetails()
        {
            string LoginID = HttpContext.User.Identity!.Name!;
            var result = _studentRepository.GetMyDetails(LoginID);
            if (result == null)
            {
                return NotFound(new { message = "This login is not linked to a student. Please contact the school office." });
            }
            return Ok(new { result = result });
        }
    }
}
