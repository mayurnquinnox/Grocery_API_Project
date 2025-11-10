using EasyGroceries.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;

namespace EasyGroceries.Tests.Helpers
{
    public static class DbContextFactory
    {
        public static EasyGroceriesDbContext CreateInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<EasyGroceriesDbContext>()
                .UseInMemoryDatabase(databaseName: $"EasyGroceriesTestDb_{Guid.NewGuid()}")
                .Options;

            return new EasyGroceriesDbContext(options);
        }
    }
}
