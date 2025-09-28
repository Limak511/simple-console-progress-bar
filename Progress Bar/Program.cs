namespace Progress_Bar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i <= 100; i++)
            {
                Console.Write($"\rProgress: [{new string('#', i / 2)}{new string(' ', 50 - i / 2)}] {i}%");
                Thread.Sleep(50);
            }
        }
    }
}
