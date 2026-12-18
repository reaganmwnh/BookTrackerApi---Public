using BookTracker.Tests.Fakes;
using BookTracker.Models.DbModels;


namespace BookTracker.Tests.Services
{
    public class TestDatabaseTests
    {
        [Fact]
        public void TestDatabase_SavedTag_VisibleFromNewContext()
        {
            using var db = new TestDatabase();

            using (var context = db.CreateContext())
            {
                context.Tags.Add(new Tag { Name = "fantasy" });
                context.SaveChanges();
            }

            using var check = db.CreateContext();
            Assert.Equal(1, check.Tags.Count());
        }
    }
}
