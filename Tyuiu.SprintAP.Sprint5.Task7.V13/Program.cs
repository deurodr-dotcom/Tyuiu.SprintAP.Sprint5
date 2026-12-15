/////////////////////////////////////////////////////////////////////////////
// Спринт #5 | Задание #7 | Вариант #13
// Тема: Добавление к решению итоговых проектов по спринту
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using Tyuiu.SprintAP.Sprint5.Task7.V13.Lib;

namespace Tyuiu.SprintAP.Sprint5.Task7.V13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Alceu. P. R | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                 *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #13                                                             *");
            Console.WriteLine("* Выполнил: Alceu Paulo Rodrigues| ИБКСб-26-1                             *");
            Console.WriteLine("* Тюменский индустриальный университет (ТИУ)                              *");
            Console.WriteLine("* Институт математики и цифровых технологий                               *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл InPutDataFileTask7V13.txt, в котором есть набор символьных     *");
            Console.WriteLine("* данных. Удалить все строчные латинские буквы из файла. Полученный       *");
            Console.WriteLine("* результат сохранить в файл OutPutDataFileTask7V13.txt.                  *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = @"C:\DataSprint5\InPutDataFileTask7V13.txt";

            if (!File.Exists(path))
            {
                path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask7V13.txt");

                if (!File.Exists(path))
                {
                    File.WriteAllText(path, "Hello, World! 123 abcXYZ");
                }
            }

            Console.WriteLine("Файл: " + path);
            Console.WriteLine(File.ReadAllText(path));

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string result = ds.LoadDataAndSave(path);

            Console.WriteLine("Файл: " + result);
            Console.WriteLine(File.ReadAllText(result));

            Console.ReadLine();
        }
    }
}
