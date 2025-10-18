using System;

namespace ADP_HW06.PaymentStrategy
{
    public class PaymentContext
    {
        private IPaymentStrategy _strategy;

        public void SetStrategy(IPaymentStrategy strategy)
        {
            _strategy = strategy;
        }

        public bool Pay(decimal amount)
        {
            if (_strategy == null)
                throw new InvalidOperationException("Payment strategy is not set.");
            
            return _strategy.Pay(amount);
        }
    }
}