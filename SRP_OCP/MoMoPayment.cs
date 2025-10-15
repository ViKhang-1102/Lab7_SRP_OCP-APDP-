using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_OCP
{
    public class MoMoPayment: IPaymentProcessor
    { 
        public string PaymentMethod => "MoMo";
        public void ProcessPayment(decimal amount)
        {
            // Logic to process MoMo payment
            Console.WriteLine($"Processing MoMo payment of {amount:C}");
        }
    }
}
