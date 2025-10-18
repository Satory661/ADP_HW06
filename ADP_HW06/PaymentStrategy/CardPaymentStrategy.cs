using System;
using System.Text.RegularExpressions;

namespace ADP_HW06.PaymentStrategy
{
    public class CardPaymentStrategy : IPaymentStrategy
    {
        public string Name => "Card";
        public string CardNumber { get; }
        public string Holder { get; }
        public string Cvv { get; }

        public CardPaymentStrategy(string cardNumber, string holder, string cvv)
        {
            CardNumber = cardNumber;
            Holder = holder;
            Cvv = cvv;
        }

        public bool Pay(decimal amount)
        {
            if (amount <= 0) return false;
            if (string.IsNullOrWhiteSpace(CardNumber) || string.IsNullOrWhiteSpace(Cvv)) return false;
            if (!Regex.IsMatch(CardNumber.Replace(" ", ""), @"^\d{13,19}$")) return false;
            if (!Regex.IsMatch(Cvv, @"^\d{3,4}$")) return false;

            Console.WriteLine($"Payment of {amount:C} made by card {Mask(CardNumber)}, holder: {Holder}");
            return true;
        }

        private static string Mask(string number)
        {
            var digits = number.Replace(" ", "");
            if (digits.Length < 8) return "****";
            return digits.Substring(0, 4) + " **** **** " + digits.Substring(digits.Length - 4);
        }
    }
}