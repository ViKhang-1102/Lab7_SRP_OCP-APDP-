using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_OCP
{
    public class PaypalPayment: IPaymentProcessor
    {
        public string PaymentMethod => "PayPal";
        public void ProcessPayment(decimal amount)
        {
            // Logic to process PayPal payment
            Console.WriteLine($"Processing PayPal payment of {amount:C}");
        }
    }
}
