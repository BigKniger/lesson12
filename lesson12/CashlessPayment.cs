using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson12
{
    public struct CashlessPayment : IPayment
    {
        public string CardNumber { get; set; }
        public DateTime IssueDate { get; set; }
        public string OwnerName { get; set; }
        public int CVC { get; set; }

        public decimal PaymentAmount { get; set; }

        public string GetPaymentType()
        {
            return "Безналичный";
        }
    }
}
