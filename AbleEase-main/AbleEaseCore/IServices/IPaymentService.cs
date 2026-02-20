using AbleEaseCore.DTOs.PaymentDTOs;
using AbleEaseDomain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.IServices
{
    public interface IPaymentService
    {
        Task<GetPayment> AddPaymentAsync(AddPayment addPayment);
        Task<GetPayment?> GetPaymentByIdAsync(Guid id);
        Task<IEnumerable<GetPayment>> GetAllPaymentsAsync();
        Task<IEnumerable<GetPayment>> GetPaymentsByPatientAsync(Guid patientSsn);
        Task<GetPayment> UpdatePaymentAsync(Guid id, UpdatePayment updatePayment);
        Task<bool> DeletePaymentAsync(Guid id);

    }
}
