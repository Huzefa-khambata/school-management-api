using HSMS.API.BO;
using HSMS.API.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HSMS.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SchoolController : ControllerBase
    {
        private readonly SchoolRepository _schoolRepository;
        private readonly SchoolSettingRepository _settingRepository;

        public SchoolController(SchoolRepository schoolRepository, SchoolSettingRepository settingRepository)
        {
            _schoolRepository = schoolRepository;
            _settingRepository = settingRepository;
        }

        // GET SCHOOL - name and address for receipts, for everyone who is logged in
        [HttpGet]
        [Route("GetSchool")]
        public JsonResult GetSchool()
        {
            var result = _schoolRepository.GetSchool();
            return new JsonResult(new { result = result });
        }

        // UPDATE SCHOOL
        [HttpPost]
        [Route("UpdateSchool")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateSchool(SchoolBO Data)
        {
            string? LoginID = HttpContext.User.Identity?.Name;

            if (string.IsNullOrWhiteSpace(Data.SchoolName))
            {
                return BadRequest(new { message = "Enter the school name." });
            }

            string logo = Data.LogoUrl ?? string.Empty;
            if (logo.Length > 300000 ||
                (logo != string.Empty && !logo.StartsWith("https://") && !logo.StartsWith("data:image/png;base64,")))
            {
                return BadRequest(new { message = "The logo can't be used. Choose a smaller picture." });
            }

            _schoolRepository.UpdateSchool(Data, LoginID);
            return Ok(new { result = true });
        }

        // GET SETTINGS - for everyone who is logged in, so a page can show what is closed
        [HttpGet]
        [Route("GetSettings")]
        public JsonResult GetSettings()
        {
            var result = _settingRepository.GetSettings();
            return new JsonResult(new { result = result });
        }

        // GET SETTING LOG
        [HttpGet]
        [Route("GetSettingLog")]
        [Authorize(Roles = "Admin")]
        public JsonResult GetSettingLog()
        {
            var result = _settingRepository.GetSettingLog();
            return new JsonResult(new { result = result });
        }

        // SAVE SETTINGS
        [HttpPost]
        [Route("SaveSettings")]
        [Authorize(Roles = "Admin")]
        public IActionResult SaveSettings(SaveSettingsBO Data)
        {
            string? LoginID = HttpContext.User.Identity?.Name;

            string? problem = SchoolSettingRepository.Check(Data.Settings);
            if (problem != null) return BadRequest(new { message = problem });

            _settingRepository.SaveSettings(Data.Settings!, LoginID);
            return Ok(new { result = true });
        }
    }
}
