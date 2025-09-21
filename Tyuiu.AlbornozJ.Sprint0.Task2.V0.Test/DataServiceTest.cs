
using Tyuiu.AlbornozJ.Sprint0.Task2.V0.Lib;

namespace Tyuiu.AlbornozJ.Sprint0.Task2.V0.Test
{
    public class DataServiceTest
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void CheckGetMessageValid()
        {
            var name = "Хулиан";
            var res = DataService.GetMessage(name);
            Assert.AreEqual("Привет..., Хулиан", res);
        }
    }
}