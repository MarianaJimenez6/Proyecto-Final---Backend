using MediatR;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Mapping;
using ECommerce.Application.Interfaces;

namespace ECommerce.Application.Features.Orders.Queries.GetOrdersByUserId;

public class GetOrdersByUserIdQueryHandler : IRequestHandler<GetOrdersByUserIdQuery, IReadOnlyList<OrderDto>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICurrentUserService _currentUser;

    public GetOrdersByUserIdQueryHandler(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        ICurrentUserService currentUser)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<OrderDto>> Handle(
        GetOrdersByUserIdQuery request,
        CancellationToken cancellationToken)
    {
        if (request.UserId != _currentUser.UserId && !_currentUser.IsAdmin)
            throw new UnauthorizedAccessException("No tenés permiso para ver estas órdenes.");

        var orders = (await _orderRepository.GetByUserIdAsync(request.UserId, cancellationToken)).ToList();
        var productIds = orders.SelectMany(o => o.Items).Select(i => i.ProductId);
        var products = await _productRepository.GetByIdsAsync(productIds, cancellationToken);
        var names = products.ToDictionary(p => p.Id, p => p.Name);

        return orders.Select(order => OrderMapper.ToDto(order, names)).ToList();
    }
}
