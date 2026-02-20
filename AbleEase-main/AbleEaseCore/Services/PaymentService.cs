using AbleEaseCore.DTOs.PaymentDTOs;
using AbleEaseCore.IServices;
using AbleEaseDomain.Entities;
using AbleEaseDomain.Enums;
using AbleEaseDomain.IRepositeries;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PaymentService> _logger;

        private readonly Func<IQueryable<Payment>, IQueryable<Payment>>[] PaymentIncludes = new Func<IQueryable<Payment>, IQueryable<Payment>>[]
        {
            q => q.Include(p => p.patient!),
            q => q.Include(p => p.financialAid!)
        };

        public PaymentService(IUnitOfWork unitOfWork, ILogger<PaymentService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        private GetPayment MapToGetPayment(Payment payment)
        {
            return new GetPayment
            {
                Id = payment.Id,
                date = payment.date,
                amount = payment.amount,
                approvalStatus = payment.approvalStatus,
                PatientSSN = payment.PatientSSN,
                FinancialId = payment.FinancialId,
                PatientName = payment.patient?.Name
            };
        }

        public async Task<GetPayment> AddPaymentAsync(AddPayment addPayment)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var patient = await _unitOfWork.Repository<Patient>().FirstOrDefaultAsync(p => p.SSN == addPayment.PatientSSN);
                if (patient == null) throw new ArgumentException($"Patient with SSN {addPayment.PatientSSN} not found.");

                if (addPayment.FinancialId.HasValue)
                {
                    var financialAid = await _unitOfWork.Repository<FinancialAid>().FirstOrDefaultAsync(fa => fa.Id == addPayment.FinancialId.Value);
                    if (financialAid == null) throw new ArgumentException($"Financial Aid with ID {addPayment.FinancialId.Value} not found.");
                }

                var payment = new Payment
                {
                    Id = Guid.NewGuid(),
                    date = DateTime.UtcNow,
                    amount = addPayment.amount,
                    approvalStatus = addPayment.ApprovalStatus,
                    PatientSSN = addPayment.PatientSSN,
                    FinancialId = addPayment.FinancialId
                };

                await _unitOfWork.Repository<Payment>().AddAsync(payment);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Payment created successfully with ID: {PaymentId}", payment.Id);

                var createdPayment = await GetPaymentByIdAsync(payment.Id);
                return createdPayment!;

            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating Payment.");
                throw;
            }
        }

        public async Task<GetPayment?> GetPaymentByIdAsync(Guid id)
        {
            try
            {
                var paymentEntities = await _unitOfWork.Repository<Payment>()
                    .GetWithAdvancedIncludesAsync(p => p.Id == id, PaymentIncludes);

                var paymentEntity = paymentEntities.FirstOrDefault();

                return paymentEntity == null ? null : MapToGetPayment(paymentEntity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving Payment with ID: {PaymentId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<GetPayment>> GetAllPaymentsAsync()
        {
            try
            {
                var payments = await _unitOfWork.Repository<Payment>()
                    .GetWithAdvancedIncludesAsync(null, PaymentIncludes);

                return payments.Select(MapToGetPayment).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all Payments.");
                throw;
            }
        }

        public async Task<IEnumerable<GetPayment>> GetPaymentsByPatientAsync(Guid patientSsn)
        {
            //try
            //{
            //    var payments = await _unitOfWork.Repository<Payment>()
            //        .GetWithAdvancedIncludesAsync(p => p.PatientSSN == patientSsn, PaymentIncludes);

            //    return payments.Select(MapToGetPayment).ToList();
            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, "Error retrieving Payments for Patient SSN: {PatientSSN}", patientSsn);
            //    throw;
            //}

            try
            {
                string sqlQuery = "EXEC dbo.GetPatientPaymentHistory @PatientSSN";
                var parameter = new SqlParameter("@PatientSSN", patientSsn);

                var spResults = await _unitOfWork.Repository<Payment>()
                    .ExecuteRawSql<SpPaymentHistoryResult>(sqlQuery, parameter);

                return spResults.Select(sp => new GetPayment
                {
                    Id = sp.Id,
                    date = sp.date,
                    amount = sp.amount,
                    approvalStatus = Enum.Parse<ApprovalStatus>(sp.approvalStatus),
                    PatientSSN = sp.PatientSSN,
                    FinancialId = sp.FinancialId,
                    PatientName = sp.PatientName
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error executing stored procedure for Patient SSN: {PatientSSN}",
                    patientSsn);
                throw;
            }
        }

        public async Task<GetPayment> UpdatePaymentAsync(Guid id, UpdatePayment updatePayment)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var paymentEntities = await _unitOfWork.Repository<Payment>()
                    .GetWithAdvancedIncludesAsync(p => p.Id == id, PaymentIncludes);

                var payment = paymentEntities.FirstOrDefault();

                if (payment == null)
                    throw new KeyNotFoundException($"Payment with ID {id} not found.");

                if (updatePayment.Amount.HasValue)
                {
                    payment.amount = updatePayment.Amount.Value;
                }
                if (updatePayment.ApprovalStatus.HasValue)
                {
                    payment.approvalStatus = updatePayment.ApprovalStatus.Value;
                }

                await _unitOfWork.Repository<Payment>().UpdateAsync(payment);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Payment updated successfully: {PaymentId}", id);

                var updatedPayment = await GetPaymentByIdAsync(id);
                return updatedPayment!;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error updating Payment with ID: {PaymentId}", id);
                throw;
            }
        }

        public async Task<bool> DeletePaymentAsync(Guid id)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var payment = await _unitOfWork.Repository<Payment>().FirstOrDefaultAsync(p => p.Id == id);

                if (payment == null)
                    return false;

                await _unitOfWork.Repository<Payment>().DeleteAsync(payment);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Payment deleted successfully: {PaymentId}", id);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting Payment with ID: {PaymentId}", id);
                throw;
            }
        }

    }
}
