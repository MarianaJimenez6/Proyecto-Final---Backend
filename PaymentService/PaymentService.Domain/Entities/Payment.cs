using PaymentService.Domain.Exceptions;

namespace PaymentService.Domain.Entities;

public enum PaymentStatus
{
    Approved,
    Rejected
}

public class Payment
{
    private const decimal ApprovalLimit = 100_000m;

    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public decimal Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public string TransactionId { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    private Payment() { }

    public static Payment Process(Guid orderId, decimal amount)
    {
        if (orderId == Guid.Empty)
            throw new InvalidPaymentException("El OrderId es obligatorio.");
        if (amount <= 0)
            throw new InvalidPaymentException("El monto debe ser mayor a cero.");

        return new Payment
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            Amount = amount,
            Status = amount < ApprovalLimit ? PaymentStatus.Approved : PaymentStatus.Rejected,
            TransactionId = $"TX-{Guid.NewGuid().ToString()[..8].ToUpperInvariant()}",
            CreatedAt = DateTime.UtcNow
        };
    }
}
