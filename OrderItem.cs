// SieMarket is an online electronics store that has been growing rapidly. The company receives hundreds
// of orders daily from customers across Europe. Each order is placed by a customer and contains one or
// more items. For every item in an order, the system records the product name, the quantity ordered, and
// the unit price at the time of purchase.
// The company has a simple discount policy: if the total value of an order exceeds 500€, the customer
// receives a 10% discount on the entire order.


// 2.1 Create the necessary C# classes to represent orders and their items with appropriate properties and
// data types.


public sealed class OrderItem
{
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }                 
    public decimal UnitPrice { get; set; }            

    public decimal LineTotal => UnitPrice * Quantity; 
}

public sealed class Order
{
    public string CustomerName { get; set; } = "";
    public DateTime PlacedAt { get; set; } = DateTime.UtcNow;

    public List<OrderItem> Items { get; set; } = new();

    
    public const decimal DiscountThreshold = 500m;
    public const decimal DiscountPercent = 0.10m;

    public decimal Subtotal => Items.Sum(i => i.LineTotal);

  
}