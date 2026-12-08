using Tyuiu.SprintAP.Sprint5.Task0.V17.Lib;

namespace Tyuiu.SprintAP.Sprint5.Task0.V17.Test
{
    [TestClass]
    public class DataServiceTest
    {
        private static double ReadResult(string path)
        {
            return double.Parse(File.ReadAllText(path));
        }

        [TestMethod]
        public void SaveToFileTextDataTest()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(3);

            Assert.AreEqual(Path.Combine(Path.GetTempPath(), "OutPutFileTask0.txt"), path);
            Assert.IsTrue(File.Exists(path));
            Assert.AreEqual(68.3, ReadResult(path), 0.0001);
        }

        [TestMethod]
        public void SaveToFileTextDataX0Test()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(0);

            Assert.AreEqual(4.1, ReadResult(path), 0.0001);
        }

        [TestMethod]
        public void SaveToFileTextDataX1Test()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(1);

            Assert.AreEqual(5.5, ReadResult(path), 0.0001);
        }

        [TestMethod]
        public void SaveToFileTextDataX2Test()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(2);

            Assert.AreEqual(22.1, ReadResult(path), 0.0001);
        }

        [TestMethod]
        public void SaveToFileTextDataNegativeXTest()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(-1);

            Assert.AreEqual(3.5, ReadResult(path), 0.0001);
        }
    }
}
