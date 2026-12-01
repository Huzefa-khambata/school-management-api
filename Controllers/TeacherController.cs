using HSMS.API.Repository;
using HSMS.API.BO;
using Microsoft.AspNetCore.Mvc;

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
        public IActionResult GetTeacherList()
        {
            try
            {
                var result = _teacherRepository.GetTeacherList();

                return Ok(result);
            }
            catch (Exception exception)
            {
                return StatusCode(500, exception.Message);
            }
        }

        // =========================================================
        // TEACHER - ADD / EDIT / DELETE
        // =========================================================

        [HttpPost]
        [Route("AddTeacher")]
        public IActionResult AddTeacher([FromBody] TeacherBO teacher)
        {
            if (teacher == null)
            {
                return BadRequest("Teacher details are required.");
            }

            try
            {
                var newId = _teacherRepository.AddTeacher(teacher);

                return Ok(new
                {
                    Success = true,
                    TeacherId = newId,
                    Message = "Teacher saved successfully."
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
        [Route("UpdateTeacher")]
        public IActionResult UpdateTeacher([FromBody] TeacherBO teacher)
        {
            if (teacher == null)
            {
                return BadRequest("Teacher details are required.");
            }

            try
            {
                _teacherRepository.UpdateTeacher(teacher);

                return Ok(new
                {
                    Success = true,
                    Message = "Teacher updated successfully."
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
        [Route("DeleteTeacher/{teacherId:int}")]
        public IActionResult DeleteTeacher(int teacherId, [FromQuery] int? lmodBy = null)
        {
            try
            {
                _teacherRepository.DeleteTeacher(teacherId, lmodBy);

                return Ok(new
                {
                    Success = true,
                    Message = "Teacher deleted successfully."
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