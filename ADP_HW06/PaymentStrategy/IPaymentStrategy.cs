namespace ADP_HW06.PaymentStrategy
{
    public interface IPaymentStrategy
    {
        string Name { get; }
        bool Pay(decimal amount);
    }
}