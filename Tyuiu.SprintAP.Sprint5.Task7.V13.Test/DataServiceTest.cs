/////////////////////////////////////////////////////////////////////////////
// Спринт #5 | Задание #7 | Вариант #13
// Тема: Добавление к решению итоговых проектов по спринту
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using Tyuiu.SprintAP.Sprint5.Task7.V13.Lib;

namespace Tyuiu.SprintAP.Sprint5.Task7.V13.Test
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
        public void LoadDataAndSaveTest()
        {
            DataService ds = new DataService();
            string input = CreateInputFile("Hello, World! Привет 123 abcXYZ");

            string output = ds.LoadDataAndSave(input);

            Assert.IsTrue(File.Exists(output));
            Assert.AreEqual("OutPutDataFileTask7V13.txt", Path.GetFileName(output));
            Assert.AreEqual("H, W! Привет 123 XYZ", File.ReadAllText(output));
        }

    }
}
