namespace ADP_HW06.CurrencyObserver
{
    public interface ISubject
    {
        void RegisterObserver(string symbol, IObserver observer);
        void RemoveObserver(string symbol, IObserver observer);
        void SetRate(string symbol, decimal rate);
    }
}