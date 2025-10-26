using System;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;

namespace BadExample
{
    // Model class
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string CustomerEmail { get; set; }
        public decimal Total { get; set; }
    }

    // TIGHTLY COUPLED CLASS - VIOLATES DI/IoC
    public class OrderProcessor
    {
        public void ProcessOrder(Order order)
        {
            // PROBLEM 1: Validation logic mixed with business logic
            if (order == null)
            {
                throw new ArgumentNullException(nameof(order));
            }

            if (order.Total <= 0)
            {
                throw new Exception("Invalid order total");
            }

            if (string.IsNullOrWhiteSpace(order.CustomerEmail))
            {
                throw new Exception("Customer email is required");
            }

            // PROBLEM 2: Hardcoded database connection - Cannot test, Cannot swap providers
            var connection = new SqlConnection("Server=localhost;Database=ShopDB;User Id=sa;Password=secret123");

            try
            {
                connection.Open();

                // PROBLEM 3: Data access logic in business logic class
                var command = new SqlCommand(
                    "INSERT INTO Orders (Id, CustomerId, CustomerEmail, Total) VALUES (@id, @cid, @email, @total)", 
                    connection);

                command.Parameters.AddWithValue("@id", order.Id);
                command.Parameters.AddWithValue("@cid", order.CustomerId);
                command.Parameters.AddWithValue("@email", order.CustomerEmail);
                command.Parameters.AddWithValue("@total", order.Total);

                command.ExecuteNonQuery();

                Console.WriteLine($"Order {order.Id} saved to database");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database error: {ex.Message}");
                throw;
            }
            finally
            {
                connection.Close();
            }

            // PROBLEM 4: Hardcoded SMTP configuration - Security risk, Cannot test
            var smtpClient = new SmtpClient("smtp.company.com", 587);
            smtpClient.Credentials = new NetworkCredential("[email protected]", "HardcodedPassword123!");
            smtpClient.EnableSsl = true;

            try
            {
                // PROBLEM 5: Email logic in business logic class
                var mailMessage = new MailMessage(
                    "[email protected]", 
                    order.CustomerEmail, 
                    "Order Confirmation", 
                    $"Your order #{order.Id} for ${order.Total} has been confirmed.");

                smtpClient.Send(mailMessage);

                Console.WriteLine($"Confirmation email sent to {order.CustomerEmail}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Email error: {ex.Message}");
                // Swallow the exception - not good practice!
            }

            Console.WriteLine($"Order {order.Id} processed successfully!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== BAD EXAMPLE: Tightly Coupled Code =====\n");

            // Create order
            var order = new Order
            {
                Id = 1001,
                CustomerId = 42,
                CustomerEmail = "[email protected]",
                Total = 299.99m
            };

            // Create processor - it will create all its own dependencies
            // This makes it impossible to:
            // - Test without a real database
            // - Test without sending real emails
            // - Swap SQL Server for another database
            // - Swap SMTP for another email provider
            var orderProcessor = new OrderProcessor();

            try
            {
                orderProcessor.ProcessOrder(order);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nFailed to process order: {ex.Message}");
                Console.WriteLine("\nThis is expected! The hardcoded connection will fail.");
                Console.WriteLine("This demonstrates the problems with tight coupling.");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
