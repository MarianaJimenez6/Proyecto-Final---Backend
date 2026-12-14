using MediatR;
using ECommerce.Application.Common.DTOs;

namespace ECommerce.Application.Features.Orders.Queries.GetOrdersByUserId;

public record GetOrdersByUserIdQuery(Guid UserId) : IRequest<IReadOnlyList<OrderDto>>;
