using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson12
{
    public struct CashPayment : IPayment
    {
        public decimal Change { get; set; }

        public decimal PaymentAmount { get; set; }

        public string GetPaymentType()
        {
            return "Наличный";
        }
    }
}
