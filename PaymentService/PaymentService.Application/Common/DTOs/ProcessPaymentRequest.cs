namespace PaymentService.Application.Common.DTOs;

public record ProcessPaymentRequest(
    Guid OrderId,
    decimal Amount
);