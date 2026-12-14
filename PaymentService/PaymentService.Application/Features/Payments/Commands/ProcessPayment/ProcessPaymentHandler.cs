using MediatR;
using PaymentService.Application.Common.DTOs;
using PaymentService.Domain.Entities;

namespace PaymentService.Application.Features.Payments.Commands.ProcessPayment;

public class ProcessPaymentHandler : IRequestHandler<ProcessPaymentCommand, ProcessPaymentResponse>
{
    public Task<ProcessPaymentResponse> Handle(ProcessPaymentCommand request, CancellationToken cancellationToken)
    {
        var payment = Payment.Process(request.OrderId, request.Amount);
        var response = new ProcessPaymentResponse(payment.Status.ToString(), payment.TransactionId);
        return Task.FromResult(response);
    }
}
