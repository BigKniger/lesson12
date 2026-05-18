using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson12
{
    public static class Task2
    {
        public static void Run()
        {
            CashlessPayment cashless = new CashlessPayment
            {
                CardNumber = "1111 2222 3333 4444",
                IssueDate = new DateTime(2024, 1, 10),
                OwnerName = "Иван Иванов",
                CVC = 123,
                PaymentAmount = 5000
            };

            Purchase<CashlessPayment> purchase1 = new Purchase<CashlessPayment>
            {
                PhoneNumber = "+380991112233",
                PurchaseAmount = 5000,
                PaymentMethod = cashless
            };

            Console.WriteLine("--- Безналичная покупка ---\n");
            Console.WriteLine(purchase1.GetInfo());

            CashPayment cash = new CashPayment
            {
                Change = 100,
                PaymentAmount = 2500
            };

            Purchase<CashPayment> purchase2 = new Purchase<CashPayment>
            {
                PhoneNumber = "+380995556677",
                PurchaseAmount = 2400,
                PaymentMethod = cash
            };

            Console.WriteLine("--- Наличная покупка ---\n");
            Console.WriteLine(purchase2.GetInfo());
        }
    }
}
