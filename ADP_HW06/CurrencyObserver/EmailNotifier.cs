using System;

namespace ADP_HW06.CurrencyObserver
{
    public class EmailNotifier : IObserver
    {
        public string Name { get; }
        private readonly string _email;

        public EmailNotifier(string email)
        {
            _email = email;
            Name = $"Email<{email}>";
        }

        public void Update(string symbol, decimal rate)
        {
            Console.WriteLine($"{Name}: notification — {symbol} = {rate}");
        }
    }
}