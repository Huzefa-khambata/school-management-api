using HSMS.API.Repository;
using HSMS.API.BO;
using Microsoft.AspNetCore.Mvc;

namespace HSMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExaminationController : ControllerBase
    {
        private readonly ExaminationRepository _examinationRepository;

        public ExaminationController(ExaminationRepository examinationRepository)
        {
            _examinationRepository = examinationRepository;
        }

        [HttpGet]
        [Route("GetExaminationList")]
        public IActionResult GetExaminationList()
        {
            try
            {
                var result = _examinationRepository.GetExaminationList();

                return Ok(result);
            }
            catch (Exception exception)
            {
                return StatusCode(500, exception.Message);
            }
        }

        // =========================================================
        // EXAMINATION - ADD / EDIT / DELETE
        // =========================================================

        [HttpPost]
        [Route("AddExamination")]
        public IActionResult AddExamination([FromBody] ExaminationBO examination)
        {
            if (examination == null)
            {
                return BadRequest("Examination details are required.");
            }

            try
            {
                var newId = _examinationRepository.AddExamination(examination);

                return Ok(new
                {
                    Success = true,
                    ExaminationId = newId,
                    Message = "Examination saved successfully."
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
        [Route("UpdateExamination")]
        public IActionResult UpdateExamination([FromBody] ExaminationBO examination)
        {
            if (examination == null)
            {
                return BadRequest("Examination details are required.");
            }

            try
            {
                _examinationRepository.UpdateExamination(examination);

                return Ok(new
                {
                    Success = true,
                    Message = "Examination updated successfully."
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
        [Route("DeleteExamination/{examinationId:int}")]
        public IActionResult DeleteExamination(int examinationId, [FromQuery] int? lmodBy = null)
        {
            try
            {
                _examinationRepository.DeleteExamination(examinationId, lmodBy);

                return Ok(new
                {
                    Success = true,
                    Message = "Examination deleted successfully."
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