using System;
using System.Collections.Generic;
using ECommercePaymentSystem;
class Program
{
    static void Main()
    {
        List<PaymentProcessor> payments = new List<PaymentProcessor>
        {
            new CreditCardProcessor(2500),
            new PayPalProcessor(1500)
        };

        foreach (PaymentProcessor payment in payments)
        {
            payment.ProcessPayment();
            payment.PrintReceipt();
        }
    }
}