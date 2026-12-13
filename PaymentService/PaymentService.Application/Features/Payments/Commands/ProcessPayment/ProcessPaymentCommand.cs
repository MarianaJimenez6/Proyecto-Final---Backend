using MediatR;
using PaymentService.Application.Common.DTOs;

namespace PaymentService.Application.Features.Payments.Commands.ProcessPayment;

public record ProcessPaymentCommand(
    Guid OrderId,
    decimal Amount
) : IRequest<ProcessPaymentResponse>;