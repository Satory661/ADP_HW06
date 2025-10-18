using System;

namespace ADP_HW06.CurrencyObserver
{
    public class ThresholdAlert : IObserver
    {
        public string Name { get; }
        private readonly decimal _min;
        private readonly decimal _max;

        public ThresholdAlert(string name, decimal min, decimal max)
        {
            Name = name;
            _min = min;
            _max = max;
        }

        public void Update(string symbol, decimal rate)
        {
            if (rate < _min)
                Console.WriteLine($"{Name}: {symbol} has fallen below {_min}, current rate is {rate}");
            else if (rate > _max)
                Console.WriteLine($"{Name}: {symbol} has risen above {_max}, current rate is {rate}");
        }
    }
}