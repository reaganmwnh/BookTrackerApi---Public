using BookTracker.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BookTracker.Tests.Fakes
{
    public class TestDatabase : IDisposable
    {

        private readonly DbContextOptions<AppDbContext> _options;
        private readonly SqliteConnection _connection;

        private bool _disposed;

        public TestDatabase()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();
            _options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;

            using var context = new AppDbContext(_options);
            context.Database.EnsureCreated();
        }

        public AppDbContext CreateContext()
        {
            return new AppDbContext(_options);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _connection.Dispose();
            _disposed = true;
        }

    }
}
