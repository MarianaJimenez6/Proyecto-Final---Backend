using MediatR;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Exceptions;

namespace ECommerce.Application.Features.Products.Commands.UpdateProduct;

public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, Unit>
{
    private readonly IProductRepository _repository;

    public UpdateProductHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (existing == null)
            throw new NotFoundException("Producto", command.Id);

        existing.UpdateDetails(command.Name, command.Description, command.Price, command.Stock);
        await _repository.UpdateAsync(existing, cancellationToken);
        return Unit.Value;
    }
}
