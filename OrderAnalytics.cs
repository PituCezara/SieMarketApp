// 2.3 Implement a method that finds and returns the name of the customer who has spent the most
// money on all their orders.


public static class OrderAnalytics{
    public static string GetTopSpenderCustomerName(List<Order> orders)
    {
        if (orders == null || orders.Count == 0)
        {
            return null;
        }

        Dictionary<string, decimal> totalPerCustomer =
            new Dictionary<string, decimal>();

       
        for (int i = 0; i < orders.Count; i++)
        {
            Order order = orders[i];

            decimal finalPrice = OrderPricing.CalculateFinalPrice(order);

         
            if (totalPerCustomer.ContainsKey(order.CustomerName))
            {
                totalPerCustomer[order.CustomerName] =
                    totalPerCustomer[order.CustomerName] + finalPrice;
            }
            else
            {
                totalPerCustomer.Add(order.CustomerName, finalPrice);
            }
        }

        string topCustomer = "";
        decimal maxMoney = 0;

        foreach (var pair in totalPerCustomer)
        {
            if (pair.Value > maxMoney)
            {
                maxMoney = pair.Value;
                topCustomer = pair.Key;
            }
        }

        return topCustomer;
    }

    // 2.4 (Bonus) Implement a method that returns the popular products along with their total quantity sold
    public static Dictionary<string, int> GetPopularProducts(List<Order> orders)
{
    Dictionary<string, int> productQuantity =
        new Dictionary<string, int>();


    for (int i = 0; i < orders.Count; i++)
    {
        Order order = orders[i];

        
        for (int j = 0; j < order.Items.Count; j++)
        {
            OrderItem item = order.Items[j];

            if (productQuantity.ContainsKey(item.ProductName))
            {
                productQuantity[item.ProductName] =
                    productQuantity[item.ProductName] + item.Quantity;
            }
            else
            {
                productQuantity.Add(item.ProductName, item.Quantity);
            }
        }
    }

    return productQuantity;
}

}
