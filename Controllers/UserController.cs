using HSMS.API.BO;
using HSMS.API.Repository;
using Microsoft.AspNetCore.Mvc;

namespace HSMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserRepository _userRepository;

        public UserController(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        [Route("GetUserList")]
        public IActionResult GetUserList()
        {
            try
            {
                var result = _userRepository.GetUserList();

                return Ok(result);
            }
            catch (Exception exception)
            {
                return StatusCode(500, exception.Message);
            }
        }


        [HttpPost]
        [Route("AddUser")]
        public IActionResult AddUser([FromBody] AddUserBO user)
        {
            try
            {
                var result = _userRepository.AddUser(user);

                return Ok(new { result = result });
            }
            catch (Exception exception)
            {
                return StatusCode(500, exception.Message);
            }
        }

        // =========================================================
        // USER - ADD / EDIT / DELETE
        // =========================================================

        [HttpPut]
        [Route("UpdateUser")]
        public IActionResult UpdateUser([FromBody] UserBO user)
        {
            if (user == null)
            {
                return BadRequest("User details are required.");
            }

            try
            {
                _userRepository.UpdateUser(user);

                return Ok(new
                {
                    Success = true,
                    Message = "User updated successfully."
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
        [Route("DeleteUser/{userId}")]
        public IActionResult DeleteUser(string userId, [FromQuery] int? lmodBy = null)
        {
            try
            {
                _userRepository.DeleteUser(userId, lmodBy);

                return Ok(new
                {
                    Success = true,
                    Message = "User deleted successfully."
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