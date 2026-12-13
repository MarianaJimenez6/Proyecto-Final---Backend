using ECommerce.Application.Common.DTOs;

namespace ECommerce.Application.Common.Interfaces;

public interface IPaymentClient
{
    Task<ProcessPaymentResponse> ProcessPaymentAsync(
        ProcessPaymentRequest request, 
        CancellationToken cancellationToken = default);
}