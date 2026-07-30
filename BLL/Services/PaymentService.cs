using BLL.DTOs.Payment;
using BLL.IServices;
using DAL.IConfiguration;
using DAL.Model;
using DAL.Model.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class PaymentService : IPaymentServics
    {
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        private Enrollment InitiateEnrollment(string studentId, Payment payment, EnrollmentType etype, EnrollmentStatus eStatus, int courseId, Course course)
        {
            return new Enrollment()
            {
                ApplicationUserId = studentId,
                CourseId = course.CourseId,
                EnrollmentType = EnrollmentType.Online,
                Status = EnrollmentStatus.Pending,
                Payment = payment,
                Course = course
            };
        }
        private Payment InitiatePayment(decimal amount, string referenceNumber , string studentId, PaymentMethod pMethod, string senderNumber
            , PaymentStatus pStatus)
        {
            return new Payment()
            {
                ApplicationUserId = studentId,
                Amount = amount,
                ReferenceNumber = referenceNumber,
                Status = pStatus,
                PaymentMethod = pMethod,
                SenderNumber = senderNumber,
                CreatedAt = DateTime.UtcNow
            };
        }

        public async Task<PaymentResponseDto> InitiatePaymentAsync(string studentId, PaymentRequestDto dto)
        {
            try
            {
                var course = await _unitOfWork.CourseRepo.GetById(dto.CourseId);
                if (course == null)
                    throw new InvalidOperationException("The course can not be found");
                    var checkDublicatedStudentEnrollments = await _unitOfWork.EnrollmentRepo.GetStudentEnrollmentAsync(studentId,dto.CourseId);
                    if (checkDublicatedStudentEnrollments != null)
                    {
                        throw new InvalidOperationException("The student is already enrolled in this course.");
                    }
                    var referenceNumber = $"PAY-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString().Substring(0, 8)}";
                    var amount = course.Price;
                    var payment = InitiatePayment(amount, referenceNumber, studentId, dto.PaymentMethod, dto.SendPhoneNumber, PaymentStatus.Pending);
                    var enrollmentCourse = await _unitOfWork.CourseRepo.GetById(dto.CourseId);
                    var enrollment = InitiateEnrollment(studentId, payment, EnrollmentType.Online, EnrollmentStatus.Pending, course.CourseId, enrollmentCourse);
                     await _unitOfWork.PaymentRepo.Add(payment);
                     await _unitOfWork.EnrollmentRepo.Add(enrollment);
                     await _unitOfWork.CompleteAsync();
                    return new PaymentResponseDto()
                    {
                        PaymentId = payment.PaymentId,
                        Amount = course.Price,
                        ReferenceNumber = referenceNumber,
                        Status = payment.Status.ToString(),
                        Instructions = $"Transfer {course.Price} EGP using {dto.PaymentMethod.ToString()}Reference: {referenceNumber} Receiver: 01012345678"
                    };
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<PendingPaymentDto>> GetPendingPaymentsAsync()
        {
            var listOfPayments = await _unitOfWork.PaymentRepo.GetAllPendingPayments();
            var pendingPaymentList = listOfPayments.OrderByDescending(c => c.CreatedAt)
                .Select( p => new PendingPaymentDto
                {
                    PaymentId = p.PaymentId,
                    StudentFullName = p.ApplicationUser.FullName,
                    StudentAccountPhone = p.ApplicationUser.PhoneNumber,
                    CourseTitle = p.Enrollments.Select(p => p.Course.Title).FirstOrDefault(),
                    Amount = p.Amount,
                    ReferenceNumber = p.ReferenceNumber,
                    SenderPhoneNumber = p.SenderNumber,
                    Status = p.Status.ToString(),
                    PaymentMethod = p.PaymentMethod.ToString(),
                    PaidAt = p.PaidAt,
                    CreatedAt = p.CreatedAt
                }).ToList();
            return pendingPaymentList;
        }
        public async System.Threading.Tasks.Task ApprovePaymentAsync(int paymentId)
        {
            var payment = await _unitOfWork.PaymentRepo.GetPaymentWithEnrollmentAsync(paymentId);

            if (payment == null)
                throw new NullReferenceException("The payment operation can not be found");

            if (payment.Status.ToString() == "Pending")
                payment.Status = PaymentStatus.Completed;
            else
                throw new InvalidOperationException("Only pending payments can be approved.");

            var enrollment = payment.Enrollments.FirstOrDefault();
            if (enrollment == null)
                throw new InvalidOperationException("Enrollment not found.");

            enrollment.Status = EnrollmentStatus.Active;
            payment.PaidAt = DateTime.UtcNow;
            await _unitOfWork.CompleteAsync();
        }
        public async System.Threading.Tasks.Task RejectPaymentAsync(int paymentId)
        {
            var payment = await _unitOfWork.PaymentRepo.GetPaymentWithEnrollmentAsync(paymentId);

            if (payment == null)
                throw new NullReferenceException("The payment operation can not be found");

            if (payment.Status.ToString() == "Pending")
                payment.Status = PaymentStatus.Failed;
            else
                throw new InvalidOperationException("Only pending payments can be approved.");

            var enrollment = payment.Enrollments.FirstOrDefault();
            if (enrollment == null)
                throw new InvalidOperationException("Enrollment not found.");

            enrollment.Status = EnrollmentStatus.Cancelled;
            await _unitOfWork.CompleteAsync();
        }
    }
}
