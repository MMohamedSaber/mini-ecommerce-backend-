namespace ECommerce.API.DTOs;

public class CreateProductDto
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int AvailableQuantity { get; set; }
}