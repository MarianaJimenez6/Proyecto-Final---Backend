using MediatR;
using PaymentService.Application.Common.DTOs;
using PaymentService.Domain.Entities;

namespace PaymentService.Application.Features.Payments.Commands.ProcessPayment;

public class ProcessPaymentHandler : IRequestHandler<ProcessPaymentCommand, ProcessPaymentResponse>
{
    // Por ahora no usamos repositorio (podemos agregarlo después si querés persistir)

    public Task<ProcessPaymentResponse> Handle(ProcessPaymentCommand request, CancellationToken cancellationToken)
    {
        // === REGLA DE NEGOCIO ===
        // Aprobamos el pago si el monto es menor a $100.000
        // (podés cambiar este valor cuando quieras)

        const decimal LIMITE_APROBACION = 100000m;

        string status;
        string transactionId = $"TX-{Guid.NewGuid().ToString()[..8].ToUpper()}";

        if (request.Amount < LIMITE_APROBACION)
        {
            status = "Approved";
        }
        else
        {
            status = "Rejected";
        }

        // Opcional: crear la entidad (por si después queremos guardarla)
        var payment = new Payment(
            request.OrderId,
            request.Amount,
            status,
            transactionId
        );

        var response = new ProcessPaymentResponse(status, transactionId);

        return Task.FromResult(response);
    }
}