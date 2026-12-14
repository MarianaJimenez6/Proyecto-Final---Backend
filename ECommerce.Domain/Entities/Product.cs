using ECommerce.Domain.Exceptions;

namespace ECommerce.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public Guid CategoryId { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Product() { }

    public Product(string name, string description, decimal price, int stock, Guid categoryId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainRuleException("El nombre es obligatorio.");
        if (price < 0)
            throw new DomainRuleException("El precio no puede ser negativo.");
        if (stock < 0)
            throw new DomainRuleException("El stock no puede ser negativo.");

        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
        CategoryId = categoryId;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(string name, string description, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainRuleException("El nombre es obligatorio.");
        if (price < 0 || stock < 0)
            throw new DomainRuleException("El precio y el stock no pueden ser negativos.");

        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
    }

    public void ReduceStock(int quantity)
    {
        if (quantity <= 0)
            throw new DomainRuleException("La cantidad debe ser mayor a cero.");
        if (quantity > Stock)
            throw new InsufficientStockException(Name, quantity, Stock);

        Stock -= quantity;
    }

    public void RestoreStock(int quantity)
    {
        if (quantity <= 0)
            throw new DomainRuleException("La cantidad a restaurar debe ser mayor a cero.");

        Stock += quantity;
    }
}
