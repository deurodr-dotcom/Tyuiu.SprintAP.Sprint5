using Tyuiu.SprintAP.Sprint5.Task1.V22.Lib;

namespace Tyuiu.SprintAP.Sprint5.Task1.V22.Test
{
    [TestClass]
    public class DataServiceTest
    {
        private static double[] ReadResults(string path)
        {
            string[] lines = File.ReadAllLines(path);
            double[] results = new double[lines.Length];

            for (int i = 0; i < lines.Length; i++)
            {
                results[i] = double.Parse(lines[i]);
            }

            return results;
        }

        [TestMethod]
        public void SaveToFileTextDataTest()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(-5, 5);

            Assert.AreEqual(Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt"), path);
            Assert.IsTrue(File.Exists(path));
        }

        [TestMethod]
        public void SaveToFileTextDataValuesTest()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(-5, 5);
            double[] expected = { -8.86, -7.19, -6.14, -4.76, -2.33, 1, 4.38, 0, 6.13, 7.07, 8.61 };
            double[] actual = ReadResults(path);

            Assert.AreEqual(expected.Length, actual.Length);

            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], actual[i], 0.0001);
            }
        }

        [TestMethod]
        public void SaveToFileTextDataDivisionByZeroTest()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(2, 2);

            Assert.AreEqual(0, ReadResults(path)[0], 0.0001);
        }

        [TestMethod]
        public void SaveToFileTextDataSingleValueTest()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(0, 0);

            Assert.AreEqual(1, ReadResults(path)[0], 0.0001);
        }
    }
}
