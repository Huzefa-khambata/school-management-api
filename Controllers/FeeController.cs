using HSMS.API.Repository;
using HSMS.API.BO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HSMS.API.Controllers
{
    [Authorize(Roles = "Admin,HOD")]
    [ApiController]
    [Route("api/[controller]")]
    public class FeeController : ControllerBase
    {
        private readonly FeeRepository _feeRepository;

        public FeeController(FeeRepository feeRepository)
        {
            _feeRepository = feeRepository;
        }

        [HttpGet]
        [Route("GetFeeStructureList")]
        public IActionResult GetFeeStructureList()
        {
            try
            {
                var result = _feeRepository.GetFeeStructureList();

                return Ok(result);
            }
            catch (Exception exception)
            {
                return StatusCode(500, exception.Message);
            }
        }

        [HttpGet]
        [Route("GetFeeList")]
        public IActionResult GetFeeList()
        {
            try
            {
                var result = _feeRepository.GetFeeList();

                return Ok(result);
            }
            catch (Exception exception)
            {
                return StatusCode(500, exception.Message);
            }
        }

        [HttpGet]
        [Route("GetFeePaymentList")]
        public IActionResult GetFeePaymentList()
        {
            try
            {
                var result = _feeRepository.GetFeePaymentList();

                return Ok(result);
            }
            catch (Exception exception)
            {
                return StatusCode(500, exception.Message);
            }
        }


        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Route("AddFeePayment")]
        public IActionResult AddFeePayment([FromBody] FeePaymentBO payment)
        {
            if (payment == null)
            {
                return BadRequest("Payment details are required.");
            }

            try
            {
                var feePaymentId = _feeRepository.AddFeePayment(payment);

                return Ok(new
                {
                    Success = true,
                    FeePaymentId = feePaymentId,
                    Message = "Fee payment saved successfully."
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

        [HttpGet]
        [Route("GetFeeReceiptList")]
        public IActionResult GetFeeReceiptList()
        {
            try
            {
                var result = _feeRepository.GetFeeReceiptList();

                return Ok(result);
            }
            catch (Exception exception)
            {
                return StatusCode(500, exception.Message);
            }
        }

        // =========================================================
        // FEE STRUCTURE - ADD / EDIT / DELETE
        // =========================================================

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Route("AddFeeStructure")]
        public IActionResult AddFeeStructure([FromBody] FeeStructureBO feeStructure)
        {
            if (feeStructure == null)
            {
                return BadRequest("Fee structure details are required.");
            }

            try
            {
                var newId = _feeRepository.AddFeeStructure(feeStructure);

                return Ok(new
                {
                    Success = true,
                    FeeStructureId = newId,
                    Message = "Fee structure saved successfully."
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
        [Route("UpdateFeeStructure")]
        public IActionResult UpdateFeeStructure([FromBody] FeeStructureBO feeStructure)
        {
            if (feeStructure == null)
            {
                return BadRequest("Fee structure details are required.");
            }

            try
            {
                _feeRepository.UpdateFeeStructure(feeStructure);

                return Ok(new
                {
                    Success = true,
                    Message = "Fee structure updated successfully."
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
        [Route("DeleteFeeStructure/{feeStructureId:int}")]
        public IActionResult DeleteFeeStructure(int feeStructureId, [FromQuery] int? lmodBy = null)
        {
            try
            {
                _feeRepository.DeleteFeeStructure(feeStructureId, lmodBy);

                return Ok(new
                {
                    Success = true,
                    Message = "Fee structure deleted successfully."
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

        // =========================================================
        // FEE - ADD / EDIT / DELETE
        // =========================================================

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Route("AddFee")]
        public IActionResult AddFee([FromBody] FeeBO fee)
        {
            if (fee == null)
            {
                return BadRequest("Fee details are required.");
            }

            try
            {
                var newId = _feeRepository.AddFee(fee);

                return Ok(new
                {
                    Success = true,
                    FeeId = newId,
                    Message = "Fee saved successfully."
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
        [Route("UpdateFee")]
        public IActionResult UpdateFee([FromBody] FeeBO fee)
        {
            if (fee == null)
            {
                return BadRequest("Fee details are required.");
            }

            try
            {
                _feeRepository.UpdateFee(fee);

                return Ok(new
                {
                    Success = true,
                    Message = "Fee updated successfully."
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
        [Route("DeleteFee/{feeId:int}")]
        public IActionResult DeleteFee(int feeId, [FromQuery] int? lmodBy = null)
        {
            try
            {
                _feeRepository.DeleteFee(feeId, lmodBy);

                return Ok(new
                {
                    Success = true,
                    Message = "Fee deleted successfully."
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