namespace Application.DTOs.Product;

public class CreateProduct : ProductBase
{
   
}

public class UpdateProduct : ProductBase
{
    public Guid Id { get; set; }
    
}


public class ProductBase
{
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public string Image { get; set; }
    public int Quantity { get; set; }

    public Guid CategoryId { get; set; }
}

public class CreateCategory
{
    public string Name { get; set; }
    public string Description { get; set; }
}