namespace ECommerce.Core.Models;

public class Order
{
    public int Id { get; set; }
    public string CustomerName { get; set; }
    public string CustomerEmail { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal DiscountRate { get; set; }
    public decimal FinalTotal { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; }
}