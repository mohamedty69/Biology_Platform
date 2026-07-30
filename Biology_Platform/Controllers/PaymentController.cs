using BLL.DTOs.Payment;
using BLL.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Biology_Platform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="Student")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentServics _paymentService;

        public PaymentController(IPaymentServics paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("InitiatePayment")]
        public async Task<IActionResult> InitiatePayment(PaymentRequestDto dto)
        {
            var studentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(studentId))
            {
                return Unauthorized();
            }

            var result = await _paymentService.InitiatePaymentAsync(studentId, dto);
            return Ok(result);
        }
    }
}
