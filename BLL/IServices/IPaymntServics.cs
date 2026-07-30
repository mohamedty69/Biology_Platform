using BLL.DTOs.Payment;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.IServices
{
    public interface IPaymntServics
    {
        public Task<PaymentResponseDto> InitiatePaymentAsync(string studentId, PaymentRequestDto dto);
        public Task<List<PendingPaymentDto>> GetPendingPaymentsAsync();
        public Task<bool> ApprovePaymentAsync(int paymentId);
        public Task<bool> RejectPaymentAsync(int paymentId);
    }
}
