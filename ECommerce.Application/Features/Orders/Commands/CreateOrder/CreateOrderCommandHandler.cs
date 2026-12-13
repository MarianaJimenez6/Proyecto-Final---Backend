using MediatR;
using ECommerce.Domain.Entities;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Interfaces;

namespace ECommerce.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDto>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IPaymentClient _paymentClient;

    public CreateOrderCommandHandler(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IPaymentClient paymentClient)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _paymentClient = paymentClient;
    }

    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        if (request.Items == null || request.Items.Count == 0)
            throw new ArgumentException("La orden debe tener al menos un producto.");

        var order = new Order(request.UserId);

        foreach (var itemDto in request.Items)
        {
            var product = await _productRepository.GetByIdAsync(itemDto.ProductId, cancellationToken);
            
            if (product == null)
                throw new KeyNotFoundException($"Producto con ID {itemDto.ProductId} no encontrado.");

            order.AddItem(product, itemDto.Quantity);
        }

        // Guardamos la orden primero (estado inicial)
        await _orderRepository.AddAsync(order, cancellationToken);

        // === Llamada al PaymentService ===
try
{
    var paymentRequest = new ProcessPaymentRequest(order.Id, order.Total);
    var paymentResponse = await _paymentClient.ProcessPaymentAsync(paymentRequest, cancellationToken);

    if (paymentResponse.Status == "Approved")
    {
        order.MarkAsConfirmed();
    }
    else
    {
        order.MarkAsCancelled();
    }

    await _orderRepository.UpdateAsync(order, cancellationToken);
}
catch (Exception)
{
    // El PaymentService no respondió o falló.
    // Dejamos la orden en Pending y podríamos loguear el error.
    // Opcional: order.MarkAsPending(); // si tenés ese método
    // Por ahora simplemente no cambiamos el estado.
}

        return new OrderDto(
            order.Id,
            order.UserId,
            order.CreatedAt,
            order.Status.ToString(),
            order.Total,
            order.Items.Select(i => new OrderItemDto(
                i.ProductId,
                "",
                i.UnitPrice,
                i.Quantity,
                i.Subtotal
            )).ToList()
        );
    }
}