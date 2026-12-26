using HSMS.API.BO;
using HSMS.API.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace HSMS.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ApprovalController : ControllerBase
    {
        private readonly ApprovalRepository _approvalRepository;

        public ApprovalController(ApprovalRepository approvalRepository)
        {
            _approvalRepository = approvalRepository;
        }

        // GET APPROVAL LIST - Admin and HOD see every request, a Teacher only their own
        [HttpGet]
        [Route("GetApprovalList")]
        [Authorize(Roles = "Admin,HOD,Teacher")]
        public JsonResult GetApprovalList(string? requestType = null, string? status = null)
        {
            string LoginID = HttpContext.User.Identity!.Name!;
            string? createdBy = User.IsInRole("Teacher") ? LoginID : null;
            var result = _approvalRepository.GetApprovalList(requestType, status, createdBy);
            return new JsonResult(new { result = result });
        }

        // GET RESULT STATUS - tells marks entry whether an exam is locked
        [HttpGet]
        [Route("GetResultStatus")]
        [Authorize(Roles = "Admin,HOD,Teacher")]
        public JsonResult GetResultStatus(string examCode)
        {
            var result = _approvalRepository.GetResultStatus(examCode);
            return new JsonResult(new { result = result });
        }

        // ADD APPROVAL - a Teacher asks for leave, the Admin for everything else
        [HttpPost]
        [Route("AddApproval")]
        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult AddApproval(ApprovalBO Data)
        {
            if (User.IsInRole("Teacher") != (Data.RequestType == "Leave"))
            {
                return BadRequest(new { message = "You can't make this kind of request." });
            }

            Data.CreatedBy = HttpContext.User.Identity!.Name;
            return Run(() => _approvalRepository.AddApproval(Data));
        }

        // APPROVE OR REJECT - HOD only. Status is Approved or Rejected
        [HttpPost]
        [Route("DecideApproval")]
        [Authorize(Roles = "HOD")]
        public IActionResult DecideApproval(ApprovalBO Data)
        {
            Data.DecidedBy = HttpContext.User.Identity!.Name;
            return Run(() => _approvalRepository.DecideApproval(Data));
        }

        // WITHDRAW - the person who asked, while it is waiting
        [HttpPost]
        [Route("WithdrawApproval")]
        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult WithdrawApproval(ApprovalBO Data)
        {
            string LoginID = HttpContext.User.Identity!.Name!;
            return Run(() => _approvalRepository.WithdrawApproval(Data.ApprovalId, LoginID));
        }

        // ISSUE TRANSFER CERTIFICATE - Admin only, after the HOD has approved it
        [HttpPost]
        [Route("IssueTransferCertificate")]
        [Authorize(Roles = "Admin")]
        public IActionResult IssueTransferCertificate(ApprovalBO Data)
        {
            string LoginID = HttpContext.User.Identity!.Name!;
            return Run(() => _approvalRepository.IssueTransferCertificate(Data.ApprovalId, LoginID));
        }

        private IActionResult Run(Func<int> save)
        {
            try
            {
                return Ok(new { result = save() });
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new { message = exception.Message });
            }
        }
    }
}
