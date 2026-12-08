using Tyuiu.SprintAP.Sprint5.Task2.V10.Lib;

namespace Tyuiu.SprintAP.Sprint5.Task2.V10.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void SaveToFileTextDataTest()
        {
            DataService ds = new DataService();
            int[,] matrix = { { 4, 3, -3 }, { -5, -6, -3 }, { -7, -9, -9 } };

            string path = ds.SaveToFileTextData(matrix);

            Assert.AreEqual(Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv"), path);
            Assert.IsTrue(File.Exists(path));
        }

        [TestMethod]
        public void SaveToFileTextDataValuesTest()
        {
            DataService ds = new DataService();
            int[,] matrix = { { 4, 3, -3 }, { -5, -6, -3 }, { -7, -9, -9 } };

            string path = ds.SaveToFileTextData(matrix);
            string[] expected = { "1;1;0", "0;0;0", "0;0;0" };
            string[] actual = File.ReadAllLines(path);

            CollectionAssert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void SaveToFileTextDataZeroTest()
        {
            DataService ds = new DataService();
            int[,] matrix = { { 0, 5, -2 }, { 7, 0, -8 }, { 0, 0, 3 } };

            string path = ds.SaveToFileTextData(matrix);
            string[] expected = { "0;1;0", "1;0;0", "0;0;1" };
            string[] actual = File.ReadAllLines(path);

            CollectionAssert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void SaveToFileTextDataDoesNotDuplicateRowsTest()
        {
            DataService ds = new DataService();
            int[,] matrix = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };

            ds.SaveToFileTextData(matrix);
            string path = ds.SaveToFileTextData(matrix);

            Assert.AreEqual(3, File.ReadAllLines(path).Length);
        }
    }
}
