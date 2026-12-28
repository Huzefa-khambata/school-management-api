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

        public SchoolController(SchoolRepository schoolRepository)
        {
            _schoolRepository = schoolRepository;
        }

        // GET SCHOOL - name and address for receipts, for everyone who is logged in
        [HttpGet]
        [Route("GetSchool")]
        public JsonResult GetSchool()
        {
            var result = _schoolRepository.GetSchool();
            return new JsonResult(new { result = result });
        }
    }
}
