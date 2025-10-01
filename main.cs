namespace ProgrammingCyclicAlgorithms
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задание 1
            Console.WriteLine("Введите строку: ");
            char[] Chars = Console.ReadLine().ToCharArray();
            for (int i = 0; i<Chars.Length; i+=2)  
                Chars[i] = Char.ToUpper(Chars[i]);
            Console.WriteLine(Chars);

            // Задание 2
            Console.WriteLine("Введите число до 1000");
            int number = int.Parse(Console.ReadLine());
            for (int i = 0; i < number && i < 1000; i++)
                Console.WriteLine(i);

            // Задание 3
            Console.WriteLine("Введите 5 элементов, которые будут добавлены в массив и выведены в обратном порядке");
            string[] stringArray = Console.ReadLine().Split(' ');
            for(int i = 4; i >= 0; i--)
                Console.WriteLine(stringArray[i]);
        }
    }
}