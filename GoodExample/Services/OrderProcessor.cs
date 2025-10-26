using System;
using GoodExample.Interfaces;
using GoodExample.Models;

namespace GoodExample.Services
{
    // Business Logic - Single Responsibility: Orchestrate order processing
    // Depends on ABSTRACTIONS, not concrete implementations
    public class OrderProcessor
    {
        private readonly IOrderValidator _orderValidator;
        private readonly IOrderRepository _orderRepository;
        private readonly IEmailService _emailService;

        // CONSTRUCTOR INJECTION: Dependencies are injected, not created
        public OrderProcessor(
            IOrderValidator orderValidator,
            IOrderRepository orderRepository,
            IEmailService emailService)
        {
            _orderValidator = orderValidator ?? throw new ArgumentNullException(nameof(orderValidator));
            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
            _emailService = emailService ?? throw new ArgumentNullException(nameof(emailService));
        }

        public void ProcessOrder(Order order)
        {
            // Validate (delegated to validator)
            _orderValidator.Validate(order);
            Console.WriteLine("[OrderProcessor] Order validated");

            // Save (delegated to repository)
            _orderRepository.Save(order);
            Console.WriteLine("[OrderProcessor] Order saved");

            // Notify (delegated to email service)
            _emailService.SendOrderConfirmation(order.CustomerEmail, order.Id, order.Total);
            Console.WriteLine("[OrderProcessor] Customer notified");

            Console.WriteLine($"[OrderProcessor] Order {order.Id} processed successfully!\n");
        }
    }
}
