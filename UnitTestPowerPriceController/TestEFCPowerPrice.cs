using Sem3Exam_REST.Models;
using Sem3Exam_REST.Services;
namespace UnitTestPowerPriceController
{
    [TestClass]
    public sealed class TestEFCPowerPrice
    {
        [TestMethod]
        public void GETTest()
        {
            EFCPowerPriceRepo repo = new();
            List<PowerPrice> prices = repo.Read(DateTime.Today, "DK1");
            Assert.IsNotEmpty(prices);
            prices = repo.Read(DateTime.Today, "DK2");
            Assert.IsNotEmpty(prices);
        }
    }
}
