using HSMS.API.Repository;
using HSMS.API.BO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HSMS.API.Controllers
{
    [Authorize(Roles = "Admin,HOD,Teacher")]
    [ApiController]
    [Route("api/[controller]")]
    public class TimetableController : ControllerBase
    {
        private readonly TimetableRepository _timetableRepository;

        public TimetableController(TimetableRepository timetableRepository)
        {
            _timetableRepository = timetableRepository;
        }

        [HttpGet]
        [Route("GetTimetableList")]
        public IActionResult GetTimetableList()
        {
            try
            {
                var result = _timetableRepository.GetTimetableList();

                return Ok(result);
            }
            catch (Exception exception)
            {
                return StatusCode(500, exception.Message);
            }
        }

        // =========================================================
        // TIMETABLE ENTRY - ADD / EDIT / DELETE
        // =========================================================

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Route("AddTimetable")]
        public IActionResult AddTimetable([FromBody] TimetableBO timetable)
        {
            if (timetable == null)
            {
                return BadRequest("Timetable entry details are required.");
            }

            try
            {
                var newId = _timetableRepository.AddTimetable(timetable);

                return Ok(new
                {
                    Success = true,
                    TimetableId = newId,
                    Message = "Timetable entry saved successfully."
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
        [Authorize(Roles = "Admin")]
        [Route("UpdateTimetable")]
        public IActionResult UpdateTimetable([FromBody] TimetableBO timetable)
        {
            if (timetable == null)
            {
                return BadRequest("Timetable entry details are required.");
            }

            try
            {
                _timetableRepository.UpdateTimetable(timetable);

                return Ok(new
                {
                    Success = true,
                    Message = "Timetable entry updated successfully."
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
        [Authorize(Roles = "Admin")]
        [Route("DeleteTimetable/{timetableId:int}")]
        public IActionResult DeleteTimetable(int timetableId, [FromQuery] int? lmodBy = null)
        {
            try
            {
                _timetableRepository.DeleteTimetable(timetableId, lmodBy);

                return Ok(new
                {
                    Success = true,
                    Message = "Timetable entry deleted successfully."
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