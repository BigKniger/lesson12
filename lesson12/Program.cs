namespace lesson12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\nВыберите задание:");
                Console.WriteLine("1 - Показ фильма");
                Console.WriteLine("2 - Покупка и способы оплаты");
                Console.WriteLine("3 - Подсчет слов через Dictionary");
                Console.WriteLine("0 - Выход");

                Console.Write("Ваш выбор: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Task1.Run();
                        break;

                    case "2":
                        Task2.Run();
                        break;

                    case "3":
                        Task3.Run();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
            }
        }
    }
}
