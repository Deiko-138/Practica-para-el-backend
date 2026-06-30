using Esperanza.Store.Products.Domain.Model.Entities;
namespace Esperanza.Store.Products.Domain.Model.Repository;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id);
    Task AddAsync(Product product);
}