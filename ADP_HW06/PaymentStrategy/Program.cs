using System;
using ADP_HW06.PaymentStrategy;

namespace ADP_HW06.PaymentStrategy
{
    class Program
    {
        static void Main()
        {
            var ctx = new PaymentContext();

            Console.WriteLine("Select payment method: 1-Card, 2-PayPal, 3-Crypto");
            var choice = (Console.ReadLine() ?? "").Trim();

            switch (choice)
            {
                case "1":
                    Console.Write("Card number: ");
                    var num = Console.ReadLine() ?? "";
                    Console.Write("Cardholder: ");
                    var holder = Console.ReadLine() ?? "";
                    Console.Write("CVV: ");
                    var cvv = Console.ReadLine() ?? "";
                    ctx.SetStrategy(new CardPaymentStrategy(num, holder, cvv));
                    break;

                case "2":
                    Console.Write("PayPal email: ");
                    var email = Console.ReadLine() ?? "";
                    ctx.SetStrategy(new PayPalPaymentStrategy(email));
                    break;

                case "3":
                    Console.Write("Wallet address: ");
                    var wallet = Console.ReadLine() ?? "";
                    Console.Write("Network: ");
                    var net = Console.ReadLine() ?? "";
                    ctx.SetStrategy(new CryptoPaymentStrategy(wallet, net));
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    return;
            }

            Console.Write("Enter amount: ");
            if (!decimal.TryParse(Console.ReadLine(), out var amount) || amount <= 0)
            {
                Console.WriteLine("Invalid amount.");
                return;
            }

            var ok = ctx.Pay(amount);
            Console.WriteLine(ok ? "Payment successful." : "Payment declined.");
        }
    }
}