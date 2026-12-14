using MediatR;
using ECommerce.Application.Common.DTOs;

namespace ECommerce.Application.Features.Orders.Commands.CreateOrder;

public record CreateOrderCommand(
    List<OrderItemCommand> Items
) : IRequest<OrderDto>;

public record OrderItemCommand(
    Guid ProductId,
    int Quantity
);
