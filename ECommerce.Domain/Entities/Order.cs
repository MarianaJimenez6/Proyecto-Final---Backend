using ECommerce.Domain.Exceptions;

namespace ECommerce.Domain.Entities;

public enum OrderStatus
{
    Pending,
    Confirmed,
    Shipped,
    Delivered,
    Cancelled
}

public class Order : BaseEntity
{
    public Guid UserId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public OrderStatus Status { get; private set; }
    public decimal Total { get; private set; }

    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order() { }

    public Order(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new DomainRuleException("El UserId es obligatorio.");

        UserId = userId;
        CreatedAt = DateTime.UtcNow;
        Status = OrderStatus.Pending;
        Total = 0;
    }

    public void AddItem(Product product, int quantity)
    {
        if (quantity <= 0)
            throw new DomainRuleException("La cantidad debe ser mayor a cero.");

        product.ReduceStock(quantity);

        var item = new OrderItem(Id, product.Id, product.Price, quantity);
        _items.Add(item);
        Total += item.Subtotal;
    }

    public void MarkAsConfirmed()
    {
        if (Status != OrderStatus.Pending)
            throw new DomainRuleException($"No se puede confirmar una orden en estado {Status}.");

        Status = OrderStatus.Confirmed;
    }

    public void MarkAsCancelled()
    {
        if (Status != OrderStatus.Pending)
            throw new DomainRuleException($"No se puede cancelar una orden en estado {Status}.");

        Status = OrderStatus.Cancelled;
    }
}
