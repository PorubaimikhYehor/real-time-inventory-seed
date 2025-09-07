using Rti.Infrastructure.Data;
using Rti.Domain.Entities;
using Microsoft.EntityFrameworkCore;

var options = new DbContextOptionsBuilder<AppDbContext>()
.UseSqlite("Data Source=/home/yp/sand-box/real-time-inventory/server/Rti.Api/app.db")
.Options;

using var db = new AppDbContext(options);

for (int i = 1; i <= 6; i++)
{
    var container = new Container
    {
        Name = $"Tank_{i:D3}",
        Properties = new List<ContainerProperty>
        {
            new ContainerProperty { Name = "Type", Value = "Tank" },
            new ContainerProperty { Name = "Size", Value = "Medium" }
        },
    };
    if (db.Containers.Any(c => c.Name == container.Name)) continue;
    db.Containers.Add(container);

}
db.SaveChanges();


Console.WriteLine("Seeding completed.");

