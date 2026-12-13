namespace PaymentService.Application.Common.DTOs;

public record ProcessPaymentResponse(
    string Status,          // "Approved" o "Rejected"
    string TransactionId
);