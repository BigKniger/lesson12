using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson12
{
    public static class Task1
    {
        public static void Run()
        {
            List<MovieShow> shows = new List<MovieShow>
            {
                new MovieShow
                {
                    MovieTitle = "Интерстеллар",
                    Hall = "Зал 1",
                    ShowDateTime = new DateTime(2026, 5, 20, 18, 0, 0),
                    SeatsCount = 120,
                    TicketPrice = 250
                },

                new MovieShow
                {
                    MovieTitle = "Аватар",
                    Hall = "Зал 2",
                    ShowDateTime = new DateTime(2026, 5, 21, 20, 30, 0),
                    SeatsCount = 100,
                    TicketPrice = 300
                },

                new MovieShow
                {
                    MovieTitle = "Дюна",
                    Hall = "Зал 3",
                    ShowDateTime = new DateTime(2026, 5, 22, 19, 0, 0),
                    SeatsCount = 90,
                    TicketPrice = 270
                },

                new MovieShow
                {
                    MovieTitle = "Матрица",
                    Hall = "Зал 1",
                    ShowDateTime = new DateTime(2026, 5, 23, 21, 0, 0),
                    SeatsCount = 80,
                    TicketPrice = 220
                },

                new MovieShow
                {
                    MovieTitle = "Титаник",
                    Hall = "Зал 2",
                    ShowDateTime = new DateTime(2026, 5, 24, 17, 30, 0),
                    SeatsCount = 110,
                    TicketPrice = 240
                }
            };

            Console.WriteLine("\n--- Список показов ---\n");

            foreach (MovieShow show in shows)
            {
                Console.WriteLine(show.Info);
                Console.WriteLine($"Полный заработок: {show.GetIncome()} грн\n");
            }

            Console.WriteLine("--- Добавление нового показа ---");

            MovieShow newShow = new MovieShow();

            Console.Write("Название фильма: ");
            newShow.MovieTitle = Console.ReadLine();

            Console.Write("Зал: ");
            newShow.Hall = Console.ReadLine();

            Console.Write("Дата и время (yyyy-MM-dd HH:mm): ");
            newShow.ShowDateTime = DateTime.Parse(Console.ReadLine());

            Console.Write("Количество мест: ");
            newShow.SeatsCount = int.Parse(Console.ReadLine());

            Console.Write("Стоимость билета: ");
            newShow.TicketPrice = decimal.Parse(Console.ReadLine());

            shows.Add(newShow);

            shows.Sort(new MovieShowComparer());

            Console.WriteLine("\n--- Отсортированный список ---\n");

            foreach (MovieShow show in shows)
            {
                Console.WriteLine(show.Info);
            }

            Console.WriteLine("--- Удаление показа ---");

            Console.Write("Введите название фильма: ");
            string title = Console.ReadLine();

            Console.Write("Введите дату и время (yyyy-MM-dd HH:mm): ");
            DateTime date = DateTime.Parse(Console.ReadLine());

            MovieShow foundShow = shows.Find(s =>
                s.MovieTitle == title &&
                s.ShowDateTime == date);

            if (!foundShow.Equals(default(MovieShow)))
            {
                shows.Remove(foundShow);
                Console.WriteLine("Показ удален.");
            }
            else
            {
                Console.WriteLine("Показ не найден.");
            }

            Console.WriteLine("\n--- Итоговый список ---\n");

            foreach (MovieShow show in shows)
            {
                Console.WriteLine(show.Info);
            }
        }
    }
}
