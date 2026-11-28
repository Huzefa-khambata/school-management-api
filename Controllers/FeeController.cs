using HSMS.API.Repository;
using HSMS.API.BO;
using Microsoft.AspNetCore.Mvc;

namespace HSMS.API.Controllers
{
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
    }
}