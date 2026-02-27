public class Program
{
    public static void Main()
    {
        // lista de comenzi
        List<Order> orders = new List<Order>();

      
        Order order1 = new Order();
        order1.CustomerName = "Ana";

        order1.Items.Add(new OrderItem
        {
            ProductName = "Mouse",
            Quantity = 2,
            UnitPrice = 100m
        }); // 200

        order1.Items.Add(new OrderItem
        {
            ProductName = "Keyboard",
            Quantity = 1,
            UnitPrice = 250m
        }); // 250

        // Total  450 
        orders.Add(order1);

        Order order2 = new Order();
        order2.CustomerName = "Ana";

        order2.Items.Add(new OrderItem
        {
            ProductName = "Monitor",
            Quantity = 1,
            UnitPrice = 600m
        }); // 600 -> cu discount = 540

        orders.Add(order2);

    
        Order order3 = new Order();
        order3.CustomerName = "Ion";

        order3.Items.Add(new OrderItem
        {
            ProductName = "Laptop",
            Quantity = 1,
            UnitPrice = 800m
        }); // 800 -> cu discount = 720

        orders.Add(order3);

        // Test1: Pret final pentru fiecare comanda
        

        Console.WriteLine("Preturi finale:");

        for (int i = 0; i < orders.Count; i++)
        {
            decimal finalPrice = OrderPricing.CalculateFinalPrice(orders[i]);
            Console.WriteLine("Comanda " + (i + 1) + " - " + finalPrice);
        }

        // Asteptat:
        // Comanda 1 -> 450
        // Comanda 2 -> 540
        // Comanda 3 -> 720

        
        // Test2: Clientul care a cheltuit cel mai mult
        

        string topCustomer =
            OrderAnalytics.GetTopSpenderCustomerName(orders);

        Console.WriteLine();
        Console.WriteLine("Clientul care a cheltuit cel mai mult: " + topCustomer);

        // Asteptat: Ana (990) vs Ion (720)

       
        // Test3: Produse populare
       

        Dictionary<string, int> popular =
            OrderAnalytics.GetPopularProducts(orders);

        Console.WriteLine();
        Console.WriteLine("Produse populare:");

        foreach (var pair in popular)
        {
            Console.WriteLine(pair.Key + " - " + pair.Value);
        }

        // Asteptat:
        // Mouse - 2
        // Keyboard - 1
        // Monitor - 1
        // Laptop - 1
    }
}