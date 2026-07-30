using BLL.DTOs.Payment;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.IServices
{
    public interface IPaymentServics
    {
        public Task<PaymentResponseDto> InitiatePaymentAsync(string studentId, PaymentRequestDto dto);
        public Task<List<PendingPaymentDto>> GetPendingPaymentsAsync();
        public Task ApprovePaymentAsync(int paymentId);
        public Task RejectPaymentAsync(int paymentId);
    }
}
