using BLL.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Biology_Platform.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    [Authorize(Roles ="Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IPaymentServics _paymentsServics;

        public AdminController(IUserService userService, IPaymentServics paymentsServics)
        {
            _userService = userService;
            _paymentsServics = paymentsServics;
        }
        [HttpGet]
        [Route("PendingAccounts")]
        public async Task<IActionResult> GetPendingAccounts()
        {
            var listOfPendingAccounts = await _userService.GetAllPendingUsers();
            if (listOfPendingAccounts != null || listOfPendingAccounts.Count() != 0) 
                return Ok(listOfPendingAccounts);
            return BadRequest("There is not any pending accounts");
        }
        [HttpGet]
        [Route("ApproveAccount")]
        public async Task<IActionResult> ApproveUserAccount(string email)
        {
            await _userService.ApproveAccountUser(email);
            return Ok();
        }
        [HttpGet]
        [Route("RejectAccount")]
        public async Task<IActionResult> RejectUserAccount(string email)
        {
            await _userService.RejectAccountUser(email);
            return Ok();
        }
        [HttpGet]
        [Route("PendingPayments")]
        public async Task<IActionResult> GetPendingPayments()
        {
            var listOfPendingPayments = await _paymentsServics.GetPendingPaymentsAsync();
            if (listOfPendingPayments != null || listOfPendingPayments.Count() != 0)
                return Ok(listOfPendingPayments);
            return BadRequest("There is not payments operations");
        }
        [HttpGet]
        [Route("ApprovePayment")]
        public async Task<IActionResult> ApprovePayment(int paymenId)
        {
            await _paymentsServics.ApprovePaymentAsync(paymenId);
            return Ok();
        }
        [HttpGet]
        [Route("RejectPayment")]
        public async Task<IActionResult> RejectPayment(int paymenId)
        {
            await _paymentsServics.RejectPaymentAsync(paymenId);
            return Ok();
        }
    }
}
