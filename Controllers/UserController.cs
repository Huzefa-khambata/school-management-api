using HSMS.API.BO;
using HSMS.API.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace HSMS.API.Controllers
{
    [Authorize(Roles = "Admin")]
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
            _userRepository.SetPassword(Data.UserId, Data.Password, LoginID);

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

        // VIEW PASSWORD
        [HttpPost]
        [Route("GetPassword")]
        public JsonResult GetPassword(UserPasswordRequest Data)
        {
            return new JsonResult(new { result = _userRepository.GetPassword(Data.UserId) });
        }

        // SET PASSWORD
        [HttpPost]
        [Route("SetPassword")]
        public JsonResult SetPassword(UserPasswordRequest Data)
        {
            string? LoginID = HttpContext.User.Identity?.Name;
            _userRepository.SetPassword(Data.UserId, Data.Password, LoginID);
            return new JsonResult(new { result = true });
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

    public class UserPasswordRequest
    {
        public string UserId { get; set; } = string.Empty;
        public string? Password { get; set; }
    }
}