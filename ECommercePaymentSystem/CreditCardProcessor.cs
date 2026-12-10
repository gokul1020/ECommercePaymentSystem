using System;
using System.Collections.Generic;
using System.Text;
namespace ECommercePaymentSystem
{
    class CreditCardProcessor : PaymentProcessor
    {
        public CreditCardProcessor(decimal amount) : base(amount)
        {
        }
        public override void ProcessPayment()
        {
            Console.WriteLine("Credit card authorization successful.");
        }
    }
}
