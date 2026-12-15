/////////////////////////////////////////////////////////////////////////////
// Спринт #5 | Задание #7 | Вариант #13
// Тема: Добавление к решению итоговых проектов по спринту
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.SprintAP.Sprint5.Task7.V13.Lib
{
    public class DataService : ISprint5Task7V13
    {
        public string LoadDataAndSave(string path)
        {
            string outputPath = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V13.txt");

            string text = File.ReadAllText(path);
            StringBuilder result = new StringBuilder();

            foreach (char symbol in text)
            {
                if (symbol < 'a' || symbol > 'z')
                {
                    result.Append(symbol);
                }
            }

            File.WriteAllText(outputPath, result.ToString());

            return outputPath;
        }
    }
}
