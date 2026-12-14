using MediatR;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Mapping;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Exceptions;

namespace ECommerce.Application.Features.Orders.Queries.GetOrderById;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICurrentUserService _currentUser;

    public GetOrderByIdQueryHandler(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        ICurrentUserService currentUser)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _currentUser = currentUser;
    }

    public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(request.OrderId, cancellationToken);
        if (order == null)
            throw new NotFoundException("Orden", request.OrderId);

        if (order.UserId != _currentUser.UserId && !_currentUser.IsAdmin)
            throw new UnauthorizedAccessException("No tenés permiso para ver esta orden.");

        var products = await _productRepository.GetByIdsAsync(
            order.Items.Select(i => i.ProductId),
            cancellationToken);

        return OrderMapper.ToDto(order, products.ToDictionary(p => p.Id, p => p.Name));
    }
}
