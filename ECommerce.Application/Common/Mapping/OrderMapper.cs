using ECommerce.Application.Common.DTOs;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Common.Mapping;

public static class OrderMapper
{
    public static OrderDto ToDto(Order order, IReadOnlyDictionary<Guid, string> productNames)
    {
        return new OrderDto(
            order.Id,
            order.UserId,
            order.CreatedAt,
            order.Status.ToString(),
            order.Total,
            order.Items.Select(item => new OrderItemDto(
                item.ProductId,
                productNames.TryGetValue(item.ProductId, out var name) ? name : string.Empty,
                item.UnitPrice,
                item.Quantity,
                item.Subtotal
            )).ToList()
        );
    }
}
