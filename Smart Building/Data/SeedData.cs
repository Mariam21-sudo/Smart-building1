
using Microsoft.EntityFrameworkCore;
using Smart_Building.Models;

namespace Smart_Building.Data
{
    public static class SeedData
    {
        public static void Seed(AppDbContext context)
        {
            if (!context.Roles.Any())
            {
                context.Roles.AddRange(
                    new Role { Name = "Admin" },
                    new Role { Name = "Manager" },
                    new Role { Name = "User" }
                );
            }

            if (!context.DeviceTypes.Any())
            {
                context.DeviceTypes.AddRange(
                    new DeviceType { Name = "Light", Category = "Lighting" },
                    new DeviceType { Name = "Air Conditioner", Category = "Climate" },
                    new DeviceType { Name = "Presence Sensor", Category = "Sensor" },
                    new DeviceType { Name = "Electricity Meter", Category = "Meter" }
                );
            }

            context.SaveChanges();
        }
    }
}
