using Tyuiu.YuschenkovDP.Sprint4.Task7.V19.Lib;

namespace Tyuiu.YuschenkovDP.Sprint4.Task7.V19.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int rows = 4;
            int columns = 2;
            string str = "90817264";

            int res = ds.Calculate(rows, columns, str);
            int wait = 3;

            Assert.AreEqual(wait, res);
        }
    }
}
