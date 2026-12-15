/////////////////////////////////////////////////////////////////////////////
// Спринт #5 | Задание #6 | Вариант #28
// Тема: Обработка текстовых файлов
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.SprintAP.Sprint5.Task6.V28.Lib
{
    public class DataService : ISprint5Task6V28
    {
        public int LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);

            return Regex.Matches(text, @"\b[1-9][0-9]{3}\b").Count;
        }
    }
}
