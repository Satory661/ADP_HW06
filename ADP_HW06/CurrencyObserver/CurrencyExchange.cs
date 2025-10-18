using System;
using System.Collections.Generic;
using System.Linq;

namespace ADP_HW06.CurrencyObserver
{
    public class CurrencyExchange : ISubject
    {
        private readonly Dictionary<string, decimal> rates = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, List<IObserver>> subscribers = new(StringComparer.OrdinalIgnoreCase);

        public void RegisterObserver(string symbol, IObserver observer)
        {
            if (!subscribers.TryGetValue(symbol, out var list))
                subscribers[symbol] = list = new List<IObserver>();

            if (!list.Contains(observer))
                list.Add(observer);
        }

        public void RemoveObserver(string symbol, IObserver observer)
        {
            if (subscribers.TryGetValue(symbol, out var list))
                list.Remove(observer);
        }

        public void SetRate(string symbol, decimal rate)
        {
            if (rate <= 0) return;

            rates[symbol] = rate;

            if (subscribers.TryGetValue(symbol, out var list))
            {
                foreach (var observer in list.ToList())
                    observer.Update(symbol, rate);
            }
        }
    }
}