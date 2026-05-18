using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson12
{
    public class Purchase<T> where T : IPayment
    {
        public string PhoneNumber { get; set; }
        public T PaymentMethod { get; set; }
        public decimal PurchaseAmount { get; set; }

        public string GetInfo()
        {
            return $"Номер телефона: {PhoneNumber}\n" +
                   $"Сумма покупки: {PurchaseAmount} грн\n" +
                   $"Тип оплаты: {PaymentMethod.GetPaymentType()}\n" +
                   $"Сумма оплаты: {PaymentMethod.PaymentAmount} грн\n";
        }
    }
}
