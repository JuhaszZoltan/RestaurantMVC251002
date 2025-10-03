namespace RestaurantMVC251002.Models;

public class Order
{
    public int OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public string? UserId { get; set; }
    public ApplicationUser User { get; set; }
    public decimal TotalAmmount { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; }

    public Order()
    {
        OrderItems = new List<OrderItem>();
    }
}