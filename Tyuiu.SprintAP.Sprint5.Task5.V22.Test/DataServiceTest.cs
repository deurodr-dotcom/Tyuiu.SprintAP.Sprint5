using Tyuiu.SprintAP.Sprint5.Task5.V22.Lib;

namespace Tyuiu.SprintAP.Sprint5.Task5.V22.Test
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
        public void LoadFromDataFileMinTest()
        {
            DataService ds = new DataService();
            string path = CreateInputFile("12 8 16");

            Assert.AreEqual(8, ds.LoadFromDataFile(path), 0.0001);
        }

        [TestMethod]
        public void LoadFromDataFileCommaSeparatorTest()
        {
            DataService ds = new DataService();
            string path = CreateInputFile("3.5 8,0 4 20");

            Assert.AreEqual(4, ds.LoadFromDataFile(path), 0.0001);
        }

        [TestMethod]
        public void LoadFromDataFileNegativeTest()
        {
            DataService ds = new DataService();
            string path = CreateInputFile("-8" + Environment.NewLine + "7" + Environment.NewLine + "12" + Environment.NewLine + "-4");

            Assert.AreEqual(-8, ds.LoadFromDataFile(path), 0.0001);
        }

        [TestMethod]
        public void LoadFromDataFileRoundingTest()
        {
            DataService ds = new DataService();
            string path = CreateInputFile("5,9999 12");

            Assert.AreEqual(12, ds.LoadFromDataFile(path), 0.0001);
        }

        [TestMethod]
        public void LoadFromDataFileZeroTest()
        {
            DataService ds = new DataService();
            string path = CreateInputFile("0 4");

            Assert.AreEqual(0, ds.LoadFromDataFile(path), 0.0001);
        }

        [TestMethod]
        public void LoadFromDataFileSemicolonTest()
        {
            DataService ds = new DataService();
            string path = CreateInputFile("24; 8; 10");

            Assert.AreEqual(8, ds.LoadFromDataFile(path), 0.0001);
        }
    }
}
