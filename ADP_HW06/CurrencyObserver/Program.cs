using System;

namespace ADP_HW06.CurrencyObserver
{
    class Program
    {
        static void Main()
        {
            var exchange = new CurrencyExchange();
            var board = new ConsoleBoard("Display");
            var alert = new ThresholdAlert("Alert", min: 90m, max: 110m);
            var email = new EmailNotifier("abdurakhmanPrime@notify.dev");

            exchange.RegisterObserver("USD/KZT", board);
            exchange.RegisterObserver("USD/KZT", alert);
            exchange.RegisterObserver("USD/KZT", email);
            exchange.RegisterObserver("EUR/KZT", board);

            exchange.SetRate("USD/KZT", 98m);
            exchange.SetRate("EUR/KZT", 520m);
            exchange.SetRate("USD/KZT", 112m);

            exchange.RemoveObserver("USD/KZT", email);
            exchange.SetRate("USD/KZT", 100m);
        }
    }
}