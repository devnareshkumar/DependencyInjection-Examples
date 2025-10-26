using System;
using System.Collections.Generic;
using System.Linq;
using GoodExample.Interfaces;
using GoodExample.Models;

namespace GoodExample.Implementations
{
    // Validator - Single Responsibility: Validate orders
    public class OrderValidator : IOrderValidator
    {
        public void Validate(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            if (order.Total <= 0)
                throw new ArgumentException("Order total must be greater than zero", nameof(order.Total));

            if (string.IsNullOrWhiteSpace(order.CustomerEmail))
                throw new ArgumentException("Customer email is required", nameof(order.CustomerEmail));

            if (!order.CustomerEmail.Contains("@"))
                throw new ArgumentException("Invalid email format", nameof(order.CustomerEmail));
        }
    }

    // In-Memory Repository - Single Responsibility: Data persistence
    // In production, this could be SqlOrderRepository, MongoOrderRepository, etc.
    public class InMemoryOrderRepository : IOrderRepository
    {
        private readonly Dictionary<int, Order> _orders = new Dictionary<int, Order>();

        public void Save(Order order)
        {
            if (_orders.ContainsKey(order.Id))
            {
                _orders[order.Id] = order;
                Console.WriteLine($"[InMemoryRepository] Order {order.Id} updated");
            }
            else
            {
                _orders.Add(order.Id, order);
                Console.WriteLine($"[InMemoryRepository] Order {order.Id} saved");
            }
        }

        public Order GetById(int id)
        {
            return _orders.ContainsKey(id) ? _orders[id] : null;
        }
    }

    // Console Email Service - Single Responsibility: Send emails
    // In production, this could be SmtpEmailService, SendGridEmailService, etc.
    public class ConsoleEmailService : IEmailService
    {
        public void SendOrderConfirmation(string customerEmail, int orderId, decimal total)
        {
            Console.WriteLine($"[EmailService] Sending confirmation email to {customerEmail}");
            Console.WriteLine($"[EmailService] Subject: Order #{orderId} Confirmed");
            Console.WriteLine($"[EmailService] Body: Your order for ${total:F2} has been confirmed.");
            Console.WriteLine($"[EmailService] Email sent successfully!");
        }
    }

    // Could easily add additional implementations:

    // public class SmtpEmailService : IEmailService
    // {
    //     private readonly string _smtpHost;
    //     private readonly int _smtpPort;
    //     private readonly string _username;
    //     private readonly string _password;
    //
    //     public SmtpEmailService(string smtpHost, int smtpPort, string username, string password)
    //     {
    //         _smtpHost = smtpHost;
    //         _smtpPort = smtpPort;
    //         _username = username;
    //         _password = password;
    //     }
    //
    //     public void SendOrderConfirmation(string customerEmail, int orderId, decimal total)
    //     {
    //         // Real SMTP implementation here
    //     }
    // }
}
