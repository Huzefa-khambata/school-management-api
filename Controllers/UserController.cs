using HSMS.API.BO;
using HSMS.API.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace HSMS.API.Controllers
{
    [Authorize(Roles = "Admin,HOD,Teacher")]
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserRepository _userRepository;

        public UserController(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // GET USER LIST
        [HttpGet]
        [Route("GetUserList")]
        public JsonResult GetUserList()
        {
            string LoginID = HttpContext.User.Identity.Name;

            var result = _userRepository.GetUserList();

            return new JsonResult(new { result = result });
        }

        // ADD USER
        [HttpPost]
        [Route("AddUser")]
        public JsonResult AddUser(AddUserBO Data)
        {
            string LoginID = HttpContext.User.Identity.Name;
            Data.CreatedBy = LoginID;

            var result = _userRepository.AddUser(Data);

            return new JsonResult(new { result = result });
        }

        // UPDATE USER
        [HttpPost]
        [Route("UpdateUser")]
        public JsonResult UpdateUser(UserBO Data)
        {
            string LoginID = HttpContext.User.Identity.Name;

            Data.LmodBy = LoginID;

            var result = _userRepository.UpdateUser(Data);

            return new JsonResult(new { result = result });
        }

        // DELETE USER
        [HttpPost]
        [Route("DeleteUser")]
        public JsonResult DeleteUser(UserBO Data)
        {
            string LoginID = HttpContext.User.Identity.Name;

            var result = _userRepository.DeleteUser(Data.UserId, LoginID);

            return new JsonResult(new { result = result });
        }
    }
}