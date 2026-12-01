using HSMS.API.Repository;
using HSMS.API.BO;
using Microsoft.AspNetCore.Mvc;

namespace HSMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClassSectionController : ControllerBase
    {
        private readonly ClassSectionRepository _classSectionRepository;

        public ClassSectionController(ClassSectionRepository classSectionRepository)
        {
            _classSectionRepository = classSectionRepository;
        }

        [HttpGet]
        [Route("GetClassSectionList")]
        public IActionResult GetClassSectionList()
        {
            try
            {
                var result = _classSectionRepository.GetClassSectionList();

                return Ok(result);
            }
            catch (Exception exception)
            {
                return StatusCode(500, exception.Message);
            }
        }

        // =========================================================
        // CLASS - ADD / EDIT / DELETE
        // =========================================================

        [HttpPost]
        [Route("AddClassSection")]
        public IActionResult AddClassSection([FromBody] ClassSectionBO classSection)
        {
            if (classSection == null)
            {
                return BadRequest("Class details are required.");
            }

            try
            {
                var newId = _classSectionRepository.AddClassSection(classSection);

                return Ok(new
                {
                    Success = true,
                    ClassSectionId = newId,
                    Message = "Class saved successfully."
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
        [Route("UpdateClassSection")]
        public IActionResult UpdateClassSection([FromBody] ClassSectionBO classSection)
        {
            if (classSection == null)
            {
                return BadRequest("Class details are required.");
            }

            try
            {
                _classSectionRepository.UpdateClassSection(classSection);

                return Ok(new
                {
                    Success = true,
                    Message = "Class updated successfully."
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
        [Route("DeleteClassSection/{classSectionId:int}")]
        public IActionResult DeleteClassSection(int classSectionId, [FromQuery] int? lmodBy = null)
        {
            try
            {
                _classSectionRepository.DeleteClassSection(classSectionId, lmodBy);

                return Ok(new
                {
                    Success = true,
                    Message = "Class deleted successfully."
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