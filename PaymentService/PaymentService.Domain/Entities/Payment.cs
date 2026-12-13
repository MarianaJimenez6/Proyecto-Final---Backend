namespace PaymentService.Domain.Entities;

public class Payment
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public decimal Amount { get; private set; }
    public string Status { get; private set; } = string.Empty;
    public string TransactionId { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    private Payment() { } // para EF Core

    public Payment(Guid orderId, decimal amount, string status, string transactionId)
    {
        Id = Guid.NewGuid();
        OrderId = orderId;
        Amount = amount;
        Status = status;
        TransactionId = transactionId;
        CreatedAt = DateTime.UtcNow;
    }
}