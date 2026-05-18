using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson12
{
    public interface IPayment
    {
        decimal PaymentAmount { get; set; }
        string GetPaymentType();
    }
}
