using HSMS.API.Repository;
using HSMS.API.BO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HSMS.API.Controllers
{
    [Authorize(Roles = "Admin,HOD,Teacher")]
    [ApiController]
    [Route("api/[controller]")]
    public class NoticeController : ControllerBase
    {
        private readonly NoticeRepository _noticeRepository;

        public NoticeController(NoticeRepository noticeRepository)
        {
            _noticeRepository = noticeRepository;
        }

        [HttpGet]
        [Route("GetNoticeList")]
        public IActionResult GetNoticeList()
        {
            try
            {
                var result = _noticeRepository.GetNoticeList();

                return Ok(result);
            }
            catch (Exception exception)
            {
                return StatusCode(500, exception.Message);
            }
        }

        // =========================================================
        // NOTICE - ADD / EDIT / DELETE
        // =========================================================

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Route("AddNotice")]
        public IActionResult AddNotice([FromBody] NoticeBO notice)
        {
            if (notice == null)
            {
                return BadRequest("Notice details are required.");
            }

            try
            {
                var newId = _noticeRepository.AddNotice(notice);

                return Ok(new
                {
                    Success = true,
                    NoticeId = newId,
                    Message = "Notice saved successfully."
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
        [Route("UpdateNotice")]
        public IActionResult UpdateNotice([FromBody] NoticeBO notice)
        {
            if (notice == null)
            {
                return BadRequest("Notice details are required.");
            }

            try
            {
                _noticeRepository.UpdateNotice(notice);

                return Ok(new
                {
                    Success = true,
                    Message = "Notice updated successfully."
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
        [Route("DeleteNotice/{noticeId:int}")]
        public IActionResult DeleteNotice(int noticeId, [FromQuery] int? lmodBy = null)
        {
            try
            {
                _noticeRepository.DeleteNotice(noticeId, lmodBy);

                return Ok(new
                {
                    Success = true,
                    Message = "Notice deleted successfully."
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