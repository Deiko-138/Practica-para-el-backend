namespace Esperanza.Store.Products.Domain.Model.Entities;

public class Product
{
    public int Id { get; }
    public string Name { get ; set; }
    public decimal Price { get; set ; }

    public Product()
    {
    }

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }
}