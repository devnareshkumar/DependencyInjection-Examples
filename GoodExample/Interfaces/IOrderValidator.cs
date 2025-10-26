namespace GoodExample.Interfaces
{
    public interface IOrderValidator
    {
        void Validate(Order order);
    }

    public interface IOrderRepository
    {
        void Save(Order order);
        Order GetById(int id);
    }

    public interface IEmailService
    {
        void SendOrderConfirmation(string customerEmail, int orderId, decimal total);
    }
}
