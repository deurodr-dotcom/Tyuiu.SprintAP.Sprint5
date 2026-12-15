/////////////////////////////////////////////////////////////////////////////
// Спринт #5 | Задание #6 | Вариант #28
// Тема: Обработка текстовых файлов
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using Tyuiu.SprintAP.Sprint5.Task6.V28.Lib;

namespace Tyuiu.SprintAP.Sprint5.Task6.V28.Test
{
    [TestClass]
    public class DataServiceTest
    {
        private static string CreateInputFile(string content)
        {
            string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            File.WriteAllText(path, content);
            return path;
        }

        [TestMethod]
        public void LoadFromDataFileTest()
        {
            DataService ds = new DataService();
            string path = CreateInputFile("1234 abc 12 99999, 5678; 100 -2024 0123 7777.");

            Assert.AreEqual(4, ds.LoadFromDataFile(path));
        }

        [TestMethod]
        public void LoadFromDataFileEmptyTest()
        {
            DataService ds = new DataService();
            string path = CreateInputFile("abc 12 345");

            Assert.AreEqual(0, ds.LoadFromDataFile(path));
        }

    }
}
