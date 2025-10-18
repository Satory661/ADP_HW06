namespace ADP_HW06.CurrencyObserver
{
    public interface IObserver
    {
        string Name { get; }
        void Update(string symbol, decimal rate);
    }
}