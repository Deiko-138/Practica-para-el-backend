using System.Reflection.Metadata;
using Esperanza.Store.Products.Domain.Model.Entities;
using Esperanza.Store.Products.Domain.Model.Commands;
using Esperanza.Store.Products.Domain.Model.Repository;
namespace Esperanza.Store.Products.Application.CommandServices;

public class ProductCommandService(IProductRepository productRepository)
{
    public async Task<Product> Handle(CreateProductCommand command)
    {
        Product product = new Product(command.Name, command.Price);
        await productRepository.AddAsync(product);
        return product;
    }
}