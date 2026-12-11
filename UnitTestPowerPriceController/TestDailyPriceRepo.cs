using Sem3Exam_REST.Services;

namespace UnitTest;

[TestClass]
public class TestDailyPriceRepo
{
    //no update so it's really a crd test
    [TestMethod]
    public void CrudTest()
    {
        DailyPriceSummaryRepo repo = new();
        //create
        Assert.IsEmpty(repo.GetAll());
        int newId = repo.Create(new());
        Assert.AreEqual(1,repo.GetAll().Count);
        // read
        Assert.IsNotNull( repo.Read(newId));
        //readall count
        repo = new();
        Assert.IsEmpty(repo.GetAll());
        const int count = 10;
        for (int i = 0; i < count; i++)
        {
            repo.Create(new());
        }
        Assert.AreEqual(count, repo.GetAll().Count);
    }
}
