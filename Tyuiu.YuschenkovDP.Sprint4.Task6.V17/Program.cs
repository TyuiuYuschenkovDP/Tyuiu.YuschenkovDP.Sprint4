using Tyuiu.YuschenkovDP.Sprint4.Task6.V17.Lib;

namespace Tyuiu.YuschenkovDP.Sprint4.Task6.V17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #4 | Выполнил: Ющенков Д. П. | АСОиУб-23-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Класс Array                                                       *");
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Вариант #17                                                             *");
            Console.WriteLine("* Выполнил: Ющенков Д. П.                                                 *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан строковый массив данных [\"Python\", \"JavaScript\", \"Java\", \"C#\",     *");
            Console.WriteLine("* \"Swift\", \"Kotlin\", \"Ruby\"] используя класс Array подсчитайте количество   *");
            Console.WriteLine("* элементов, длина которых равна 6.                                       *");
            Console.WriteLine("***************************************************************************");

            string[] array = new string[] { "Python", "JavaScript", "Java", "C#", "Swift", "Kotlin", "Ruby" };

            Console.WriteLine("Исходный массив строк:");
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i] + "\t");
            }

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            int res = ds.Calculate(array);
            Console.WriteLine("Количество элементов длиной 6 = " + res);

            Console.ReadKey();
        }
    }
}
