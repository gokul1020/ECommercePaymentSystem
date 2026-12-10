using System;
using System.Collections.Generic;
using System.Text;

namespace ECommercePaymentSystem
{
    class PayPalProcessor : PaymentProcessor
    {
        public PayPalProcessor(decimal amount) : base(amount)
        {
        }
        public override void ProcessPayment()
        {
            Console.WriteLine("PayPal login check successful.");
        }
    }
}
