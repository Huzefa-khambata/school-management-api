using HSMS.API.Repository;
using HSMS.API.BO;
using Microsoft.AspNetCore.Mvc;

namespace HSMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly StudentRepository _studentRepository;

        public StudentController(StudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        [HttpGet]
        [Route("GetStudentList")]
        public IActionResult GetStudentList()
        {
            try
            {
                var result = _studentRepository.GetStudentList();

                return Ok(result);
            }
            catch (Exception exception)
            {
                return StatusCode(500, exception.Message);
            }
        }

        // =========================================================
        // STUDENT - ADD / EDIT / DELETE
        // =========================================================

        [HttpPost]
        [Route("AddStudent")]
        public IActionResult AddStudent([FromBody] StudentBO student)
        {
            if (student == null)
            {
                return BadRequest("Student details are required.");
            }

            try
            {
                var newId = _studentRepository.AddStudent(student);

                return Ok(new
                {
                    Success = true,
                    StudentId = newId,
                    Message = "Student saved successfully."
                });
            }
            catch (ArgumentException exception)
            {
                return BadRequest(exception.Message);
            }
            catch (Exception exception)
            {
                return StatusCode(500, exception.Message);
            }
        }

        [HttpPut]
        [Route("UpdateStudent")]
        public IActionResult UpdateStudent([FromBody] StudentBO student)
        {
            if (student == null)
            {
                return BadRequest("Student details are required.");
            }

            try
            {
                _studentRepository.UpdateStudent(student);

                return Ok(new
                {
                    Success = true,
                    Message = "Student updated successfully."
                });
            }
            catch (ArgumentException exception)
            {
                return BadRequest(exception.Message);
            }
            catch (Exception exception)
            {
                return StatusCode(500, exception.Message);
            }
        }

        [HttpDelete]
        [Route("DeleteStudent/{studentId:int}")]
        public IActionResult DeleteStudent(int studentId, [FromQuery] int? lmodBy = null)
        {
            try
            {
                _studentRepository.DeleteStudent(studentId, lmodBy);

                return Ok(new
                {
                    Success = true,
                    Message = "Student deleted successfully."
                });
            }
            catch (ArgumentException exception)
            {
                return BadRequest(exception.Message);
            }
            catch (Exception exception)
            {
                return StatusCode(500, exception.Message);
            }
        }
    }
}