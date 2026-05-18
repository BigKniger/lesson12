using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson12
{
    public struct MovieShow
    {
        public string MovieTitle { get; set; }
        public string Hall { get; set; }
        public DateTime ShowDateTime { get; set; }
        public int SeatsCount { get; set; }
        public decimal TicketPrice { get; set; }

        public string Info
        {
            get
            {
                return $"Фильм: {MovieTitle}\n" +
                       $"Зал: {Hall}\n" +
                       $"Дата и время: {ShowDateTime}\n" +
                       $"Количество мест: {SeatsCount}\n" +
                       $"Стоимость билета: {TicketPrice} грн\n";
            }
        }

        public decimal GetIncome(int peopleCount = -1)
        {
            if (peopleCount == -1)
            {
                peopleCount = SeatsCount;
            }

            return peopleCount * TicketPrice;
        }
    }
}
