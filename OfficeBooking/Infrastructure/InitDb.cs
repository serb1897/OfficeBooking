using OfficeBooking.Models.ORM;

namespace OfficeBooking.Infrastructure
{
    public static class InitDb
    {
        public static void SeedData(ApplicationContext db)
        {
            db.Offices.AddRange(
                new Office { Name = "Main", Address = "Broadway, 1" },
                new Office { Name = "Second", Address = "Piccadilly, 1" },
                new Office { Name = "Additional", Address = "Champs-Elysees, 1" }
            );

            db.Employees.AddRange(
                new Employee { Name = "John Smith", Position = "Boss" },
                new Employee { Name = "Jessica Johnson", Position = "Manager" }
            );

            db.SaveChanges();

            var offices = db.Offices.ToList();

            db.Rooms.AddRange(
                new Room { Name = "101", OfficeId = offices[0].Id, Capacity = 6 },
                new Room { Name = "201", OfficeId = offices[1].Id, Capacity = 8 },
                new Room { Name = "202", OfficeId = offices[1].Id, Capacity = 6 },
                new Room { Name = "301", OfficeId = offices[2].Id, Capacity = 12 },
                new Room { Name = "302", OfficeId = offices[2].Id, Capacity = 6 },
                new Room { Name = "303", OfficeId = offices[2].Id, Capacity = 4 }
            );

            db.SaveChanges();
        }
    }
}
