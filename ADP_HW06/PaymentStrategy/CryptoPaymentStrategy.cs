using System;

namespace ADP_HW06.PaymentStrategy
{
    public class CryptoPaymentStrategy : IPaymentStrategy
    {
        public string Name => "Crypto";
        public string Wallet { get; }
        public string Network { get; }

        public CryptoPaymentStrategy(string wallet, string network)
        {
            Wallet = wallet;
            Network = network;
        }

        public bool Pay(decimal amount)
        {
            if (amount <= 0) return false;
            if (string.IsNullOrWhiteSpace(Wallet) || string.IsNullOrWhiteSpace(Network)) return false;

            Console.WriteLine($"Payment of {amount:C} using cryptocurrency on the {Network} network, wallet {Short(Wallet)}");
            return true;
        }

        private static string Short(string w)
        {
            if (w.Length <= 10) return w;
            return w.Substring(0, 6) + "..." + w.Substring(w.Length - 4);
        }
    }
}