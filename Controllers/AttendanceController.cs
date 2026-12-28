using HSMS.API.Repository;
using HSMS.API.BO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HSMS.API.Controllers
{
    [Authorize(Roles = "Admin,HOD,Teacher")]
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private readonly AttendanceRepository _attendanceRepository;

        public AttendanceController(AttendanceRepository attendanceRepository)
        {
            _attendanceRepository = attendanceRepository;
        }

        [HttpGet]
        [Route("GetAttendanceList")]
        public IActionResult GetAttendanceList()
        {
            try
            {
                var result = _attendanceRepository.GetAttendanceList();

                return Ok(result);
            }
            catch (Exception exception)
            {
                return StatusCode(500, exception.Message);
            }
        }

        // =========================================================
        // ATTENDANCE - ADD / EDIT / DELETE
        // =========================================================

        [HttpPost]
        [Authorize(Roles = "Admin,Teacher")]
        [Route("AddAttendance")]
        public IActionResult AddAttendance([FromBody] AttendanceBO attendance)
        {
            if (attendance == null)
            {
                return BadRequest("Attendance details are required.");
            }

            try
            {
                var newId = _attendanceRepository.AddAttendance(attendance);

                return Ok(new
                {
                    Success = true,
                    AttendanceId = newId,
                    Message = "Attendance saved successfully."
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
        [Authorize(Roles = "Admin,Teacher")]
        [Route("UpdateAttendance")]
        public IActionResult UpdateAttendance([FromBody] AttendanceBO attendance)
        {
            if (attendance == null)
            {
                return BadRequest("Attendance details are required.");
            }

            try
            {
                _attendanceRepository.UpdateAttendance(attendance);

                return Ok(new
                {
                    Success = true,
                    Message = "Attendance updated successfully."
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
        [Authorize(Roles = "Admin,Teacher")]
        [Route("DeleteAttendance/{attendanceId:int}")]
        public IActionResult DeleteAttendance(int attendanceId, [FromQuery] int? lmodBy = null)
        {
            try
            {
                _attendanceRepository.DeleteAttendance(attendanceId, lmodBy);

                return Ok(new
                {
                    Success = true,
                    Message = "Attendance deleted successfully."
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