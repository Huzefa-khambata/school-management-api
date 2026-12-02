using HSMS.API.Repository;
using HSMS.API.BO;
using Microsoft.AspNetCore.Mvc;
using System;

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
        public JsonResult GetClassSectionList()
        {
            var result = _classSectionRepository.GetClassSectionList();

            return new JsonResult(new { result = result });
        }

        [HttpPut]
        [Route("EditClassSection")]
        public JsonResult EditClassSection(ClassSectionBO Data)
        {
            int LoginID = Int32.Parse(HttpContext.User.Identity.Name);

            Data.LmodBy = LoginID;

            var result = _classSectionRepository.EditClassSection(Data.ClassName, Data.SectionName, Data);

            return new JsonResult(new { result = result });
        }

        [HttpDelete]
        [Route("DeleteClassSection")]
        public JsonResult DeleteClassSection(ClassSectionBO Data)
        {
            int LoginID = Int32.Parse(HttpContext.User.Identity.Name);
            var result = _classSectionRepository.DeleteClassSection(Data.ClassName, Data.SectionName, LoginID);
            return new JsonResult(new { result = result });
        }
    }
}