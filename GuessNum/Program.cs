namespace Program
{
    public class Program
    {
        static Random rnd = new Random();
        static string repeat = "y";
        public static void Main()
        {
            while (repeat == "y")
            {
                int random_num = rnd.Next(1, 100);
                for (int tries = 0; tries < 7; tries++)
                {
                    Console.WriteLine($"Угадай число. У тебя осталось {7-tries} попыток");
                    int us_num = int.Parse(Console.ReadLine());

                    if (us_num == random_num)
                    {
                        Console.WriteLine("Ты угадал!");
                    }
                    else
                    {
                        if (us_num > random_num)
                        {
                            Console.WriteLine("Загаданное число меньше");
                        }
                        else if (us_num < random_num)
                        {
                            Console.WriteLine("Загаданное число больше");
                        }
                    }
                }
                Thread.Sleep(500);
                Console.Clear();
                Console.WriteLine("Хотите повторить? (y/n)");
                repeat = Console.ReadLine();
                Console.Clear();
            }
        }
    }
}