using System;

namespace ADP_HW06.CurrencyObserver
{
    public class ConsoleBoard : IObserver
    {
        public string Name { get; }

        public ConsoleBoard(string name)
        {
            Name = name;
        }

        public void Update(string symbol, decimal rate)
        {
            Console.WriteLine($"{Name}: {symbol} = {rate}");
        }
    }
}