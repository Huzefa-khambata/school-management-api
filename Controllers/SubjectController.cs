using HSMS.API.Repository;
using HSMS.API.BO;
using Microsoft.AspNetCore.Mvc;

namespace HSMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubjectController : ControllerBase
    {
        private readonly SubjectRepository _subjectRepository;

        public SubjectController(SubjectRepository subjectRepository)
        {
            _subjectRepository = subjectRepository;
        }

        [HttpGet]
        [Route("GetSubjectList")]
        public IActionResult GetSubjectList()
        {
            try
            {
                var result = _subjectRepository.GetSubjectList();

                return Ok(result);
            }
            catch (Exception exception)
            {
                return StatusCode(500, exception.Message);
            }
        }

        // =========================================================
        // SUBJECT - ADD / EDIT / DELETE
        // =========================================================

        [HttpPost]
        [Route("AddSubject")]
        public IActionResult AddSubject([FromBody] SubjectBO subject)
        {
            if (subject == null)
            {
                return BadRequest("Subject details are required.");
            }

            try
            {
                var newId = _subjectRepository.AddSubject(subject);

                return Ok(new
                {
                    Success = true,
                    SubjectId = newId,
                    Message = "Subject saved successfully."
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
        [Route("UpdateSubject")]
        public IActionResult UpdateSubject([FromBody] SubjectBO subject)
        {
            if (subject == null)
            {
                return BadRequest("Subject details are required.");
            }

            try
            {
                _subjectRepository.UpdateSubject(subject);

                return Ok(new
                {
                    Success = true,
                    Message = "Subject updated successfully."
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
        [Route("DeleteSubject/{subjectId:int}")]
        public IActionResult DeleteSubject(int subjectId, [FromQuery] int? lmodBy = null)
        {
            try
            {
                _subjectRepository.DeleteSubject(subjectId, lmodBy);

                return Ok(new
                {
                    Success = true,
                    Message = "Subject deleted successfully."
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