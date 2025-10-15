using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_OCP
{
    public class ZaloPayment: IPaymentProcessor
    {
        public string PaymentMethod => "ZaloPay";
        public void ProcessPayment(decimal amount)
        {
            // Logic to process ZaloPay payment
            Console.WriteLine($"Processing ZaloPay payment of {amount:C}");
        }
    }
}
