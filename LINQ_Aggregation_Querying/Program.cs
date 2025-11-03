namespace LINQ_Aggregation_Querying
{    
    internal class Program
    {       
        static void Main(string[] args)
        {
            List<Person> people = new List<Person>
            {
                new Person { Id = 1, Name = "Alice", Age = 30, Email = "alice@example.com" },
                new Person { Id = 2, Name = "Bob", Age = 25, Email = "" },
                new Person { Id = 3, Name = "Charlie", Age = 35, Email = "charlie@example.com" },
                new Person { Id = 4, Name = "Diana", Age = 40, Email = "diana@example.com" }
            };

            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 1, PersonId = 1, Amount = 100, OrderDate = new DateTime(2025, 01, 15) },
                new Order { OrderId = 2, PersonId = 2, Amount = 50,  OrderDate = new DateTime(2025, 02, 20) },
                new Order { OrderId = 3, PersonId = 1, Amount = 75,  OrderDate = new DateTime(2025, 03, 05) },
                new Order { OrderId = 4, PersonId = 3, Amount = 120, OrderDate = new DateTime(2025, 03, 15) },
                new Order { OrderId = 5, PersonId = 4, Amount = 200, OrderDate = new DateTime(2025, 04, 10) }
            };

            //var personOrders = orders.GroupBy(o => o.PersonId)
            //    .Select(o => new { PersonId = o.Key, Count = o.Count(), Total = o.Sum(x => x.Amount) });

            //foreach (var order in personOrders)
            //    Console.WriteLine("PersonId: " + order.PersonId + " No.of Orders: " + order.Count + " Amount: " + order.Total);

            // 1. Aggregation Operations
            Console.WriteLine("-- Aggregation Operations --");

            var personOrders = from p in people
                               join o in orders on p.Id equals o.PersonId into po
                               select new
                               {
                                   PersonName = p.Name,
                                   OrderCount = po.Count(),
                                   TotalAmount = po.Sum(x => x.Amount),
                                   MinAmount = po.Any() ? po.Min(x => x.Amount) : 0,
                                   MaxAmount = po.Any() ? po.Max(x => x.Amount) : 0,
                                   AvgAmount = po.Any() ? po.Average(x => x.Amount) : 0
                               };

            foreach (var item in personOrders)
            {
                Console.WriteLine($"{item.PersonName} - Orders: {item.OrderCount}, Total: {item.TotalAmount}, " +
                                  $"Min: {item.MinAmount}, Max: {item.MaxAmount}, Avg: {item.AvgAmount:F2}");
            }

            var avgOlder30 = (from p in people
                              join o in orders on p.Id equals o.PersonId
                              where p.Age > 30
                              select o.Amount).Average();

            Console.WriteLine($"\nAverage order amount for people older than 30: {avgOlder30:F2}");

            // 2. Element Operators
            Console.WriteLine("\n-- Element Operators --");

            DateTime targetDate = new DateTime(2025, 3, 5);
            var orderOnDate = orders.SingleOrDefault(o => o.OrderDate == targetDate);

            if (orderOnDate != null)
                Console.WriteLine($"Order on {targetDate.ToShortDateString()}: ID {orderOnDate.OrderId}, Amount {orderOnDate.Amount}");
            else
                Console.WriteLine($"No order found on {targetDate.ToShortDateString()}");

            var firstLargeOrder = orders.FirstOrDefault(o => o.Amount > 150);
            Console.WriteLine(firstLargeOrder != null
                ? $"First order > 150: ID {firstLargeOrder.OrderId}, Amount {firstLargeOrder.Amount}"
                : "No order found with amount > 150");

            // 3. Quantifier Operators
            Console.WriteLine("\n-- Quantifier Operators --");

            bool allHaveOrders = people.All(p => orders.Any(o => o.PersonId == p.Id));
            bool anyLargeOrder = orders.Any(o => o.Amount > 250);

            Console.WriteLine($"All people have at least one order: {allHaveOrders}");
            Console.WriteLine($"Any order greater than 250: {anyLargeOrder}");

            // 4. Collection Conversion
            Console.WriteLine("\n-- Collection Conversion --");

            var orderDict = orders
                .GroupBy(o => people.First(p => p.Id == o.PersonId).Name)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var oD in orderDict)
            {
                Console.WriteLine($"{oD.Key} has {oD.Value.Count} order(s).");
            }
        }
    }
}
