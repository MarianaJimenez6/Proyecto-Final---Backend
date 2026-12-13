namespace ECommerce.Application.Common.DTOs;

public record ProcessPaymentResponse(
    string Status,          // "Approved" o "Rejected"
    string TransactionId
);