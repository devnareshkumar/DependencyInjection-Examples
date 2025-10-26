using System;
using GoodExample.Implementations;
using GoodExample.Interfaces;
using GoodExample.Models;
using GoodExample.Services;

namespace GoodExample
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== GOOD EXAMPLE: Dependency Injection =====\n");

            // COMPOSITION ROOT: Where we wire up dependencies
            // In a real application, this would be done by a DI container
            // (e.g., Microsoft.Extensions.DependencyInjection)

            // Create concrete implementations
            IOrderValidator validator = new OrderValidator();
            IOrderRepository repository = new InMemoryOrderRepository();
            IEmailService emailService = new ConsoleEmailService();

            // INJECT dependencies into OrderProcessor
            var orderProcessor = new OrderProcessor(validator, repository, emailService);

            // Create an order
            var order = new Order
            {
                Id = 1001,
                CustomerId = 42,
                CustomerEmail = "[email protected]",
                Total = 299.99m
            };

            // Process the order
            try
            {
                orderProcessor.ProcessOrder(order);
                Console.WriteLine("SUCCESS! ✓\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n");
            }

            // Demonstrate flexibility: Easy to swap implementations
            Console.WriteLine("===== Demonstrating Flexibility =====\n");
            Console.WriteLine("Let's process another order with the SAME OrderProcessor,");
            Console.WriteLine("but we could easily swap any of its dependencies!\n");

            var order2 = new Order
            {
                Id = 1002,
                CustomerId = 99,
                CustomerEmail = "[email protected]",
                Total = 149.50m
            };

            orderProcessor.ProcessOrder(order2);

            Console.WriteLine("===== Benefits of Dependency Injection =====\n");
            Console.WriteLine("✓ OrderProcessor doesn't know about InMemoryRepository or ConsoleEmailService");
            Console.WriteLine("✓ We can swap InMemoryRepository for SqlRepository without changing OrderProcessor");
            Console.WriteLine("✓ We can swap ConsoleEmailService for SmtpEmailService without changing OrderProcessor");
            Console.WriteLine("✓ Easy to test: inject mock implementations");
            Console.WriteLine("✓ Each class has a single responsibility");
            Console.WriteLine("✓ Follows SOLID principles, especially Dependency Inversion\n");

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
