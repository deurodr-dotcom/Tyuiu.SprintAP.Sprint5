using Tyuiu.SprintAP.Sprint5.Task4.V4.Lib;

namespace Tyuiu.SprintAP.Sprint5.Task4.V4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            string path = Path.Combine("C:\\", "DataSprint5", "InPutDataFileTask4V0.txt");

            Console.Title = "Спринт #5 | Выполнил: Alceu. P. R | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Работа с файлами                                                  *");
            Console.WriteLine("* Задание #4                                                              *");
            Console.WriteLine("* Вариант #4                                                              *");
            Console.WriteLine("* Выполнил: Alceu Paulo Rodrigues| ИБКСб-26-1                             *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл C:\\DataSprint5\\InPutDataFileTask4V0.txt, в котором есть        *");
            Console.WriteLine("* вещественное значение. Прочитать значение из файла и подставить вместо *");
            Console.WriteLine("* X в формулу y = 0.25x / cos(x). Вычислить значение по формуле           *");
            Console.WriteLine("* (полученное значение округлить до трёх знаков после запятой) и вернуть  *");
            Console.WriteLine("* полученный результат на консоль.                                        *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Путь к файлу: " + path);
            Console.WriteLine("x = " + File.ReadAllText(path).Trim());

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            double result = ds.LoadFromDataFile(path);
            Console.WriteLine("y = " + result);

            Console.ReadLine();
        }
    }
}
