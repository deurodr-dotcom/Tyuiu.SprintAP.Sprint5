using Tyuiu.SprintAP.Sprint5.Task1.V22.Lib;

namespace Tyuiu.SprintAP.Sprint5.Task1.V22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            int startValue = -5;
            int stopValue = 5;

            Console.Title = "Спринт #5 | Выполнил: Alceu. P. R | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Работа с файлами                                                  *");
            Console.WriteLine("* Задание #1                                                              *");
            Console.WriteLine("* Вариант #22                                                             *");
            Console.WriteLine("* Выполнил: Alceu Paulo Rodrigues| ИБКСб-26-1                             *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дана функция F(x) = sin(x) + (cos(x) + 1) / (2 - x) + 2x.               *");
            Console.WriteLine("* Произвести табулирование F(x) на заданном диапазоне [-5; 5] с шагом 1.  *");
            Console.WriteLine("* Произвести проверку деления на ноль. При делении на ноль вернуть        *");
            Console.WriteLine("* значение 0. Результат сохранить в текстовый файл OutPutFileTask1.txt    *");
            Console.WriteLine("* и вывести на консоль в таблицу. Значения округлить до двух знаков       *");
            Console.WriteLine("* после запятой.                                                          *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Диапазон: [" + startValue + "; " + stopValue + "]");
            Console.WriteLine("Шаг: 1");

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string path = ds.SaveToFileTextData(startValue, stopValue);
            string[] lines = File.ReadAllLines(path);

            Console.WriteLine(string.Format("{0,4}  {1,12}", "x", "F(x)"));
            Console.WriteLine("----------------------");

            int i = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                Console.WriteLine($"{x,4}  {lines[i],12}");
                i++;
            }

            Console.ReadLine();
        }
    }
}
