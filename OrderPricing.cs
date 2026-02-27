// 2.2 Implement a method that calculates the final price of an order, applying the discount rule when
// applicable.




public static class OrderPricing
{
    public static decimal CalculateFinalPrice(Order order)
    {
        if (order == null) throw new ArgumentNullException(nameof(order));

        decimal subtotal = order.Subtotal;

        if (subtotal > Order.DiscountThreshold)
        {
            decimal discount = subtotal * Order.DiscountPercent;
            return subtotal - discount;
        }

        return subtotal;
    }
}
