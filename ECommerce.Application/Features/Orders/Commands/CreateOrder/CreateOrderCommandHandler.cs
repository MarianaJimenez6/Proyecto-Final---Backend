using MediatR;
using Microsoft.Extensions.Logging;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Mapping;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;

namespace ECommerce.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDto>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IPaymentClient _paymentClient;
    private readonly ICurrentUserService _currentUser;
    private readonly ILogger<CreateOrderCommandHandler> _logger;

    public CreateOrderCommandHandler(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IPaymentClient paymentClient,
        ICurrentUserService currentUser,
        ILogger<CreateOrderCommandHandler> logger)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _paymentClient = paymentClient;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = new Order(_currentUser.UserId);
        var products = new List<Product>();

        foreach (var itemDto in request.Items)
        {
            var product = await _productRepository.GetByIdAsync(itemDto.ProductId, cancellationToken);
            if (product == null)
                throw new NotFoundException("Producto", itemDto.ProductId);

            order.AddItem(product, itemDto.Quantity);
            products.Add(product);
        }

        await _orderRepository.AddAsync(order, cancellationToken);

        ProcessPaymentResponse? paymentResponse = null;
        try
        {
            paymentResponse = await _paymentClient.ProcessPaymentAsync(
                new ProcessPaymentRequest(order.Id, order.Total),
                cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or TimeoutException)
        {
            _logger.LogWarning(
                ex,
                "PaymentService no respondió para la orden {OrderId}. La orden queda Pending.",
                order.Id);
        }

        if (paymentResponse is not null)
        {
            if (paymentResponse.Status == "Approved")
            {
                order.MarkAsConfirmed();
            }
            else
            {
                foreach (var item in order.Items)
                {
                    var product = products.First(p => p.Id == item.ProductId);
                    product.RestoreStock(item.Quantity);
                }

                order.MarkAsCancelled();
            }

            await _orderRepository.UpdateAsync(order, cancellationToken);
        }

        var names = products.ToDictionary(p => p.Id, p => p.Name);
        return OrderMapper.ToDto(order, names);
    }
}
