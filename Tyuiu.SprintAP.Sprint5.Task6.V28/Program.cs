/////////////////////////////////////////////////////////////////////////////
// Спринт #5 | Задание #6 | Вариант #28
// Тема: Обработка текстовых файлов
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using Tyuiu.SprintAP.Sprint5.Task6.V28.Lib;

namespace Tyuiu.SprintAP.Sprint5.Task6.V28
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Alceu. P. R | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Обработка текстовых файлов                                        *");
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Вариант #28                                                             *");
            Console.WriteLine("* Выполнил: Alceu Paulo Rodrigues| ИБКСб-26-1                             *");
            Console.WriteLine("* Тюменский индустриальный университет (ТИУ)                              *");
            Console.WriteLine("* Институт математики и цифровых технологий                               *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл InPutDataFileTask6V28.txt, в котором есть набор символьных     *");
            Console.WriteLine("* данных. Найти количество четырехзначных чисел в заданной строке.        *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = @"C:\DataSprint5\InPutDataFileTask6V28.txt";

            if (!File.Exists(path))
            {
                path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask6V28.txt");

                if (!File.Exists(path))
                {
                    File.WriteAllText(path, "1234 abc 12 5678 99999 2024");
                }
            }

            Console.WriteLine("Файл: " + path);
            Console.WriteLine(File.ReadAllText(path));

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            int result = ds.LoadFromDataFile(path);

            Console.WriteLine("Количество четырехзначных чисел = " + result);

            Console.ReadLine();
        }
    }
}
