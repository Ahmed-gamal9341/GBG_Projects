using EstateFlow.src.Models;
using EstateFlow.src.Models.Enums;
using EstateFlow.src.Models.Properties;
using EstateFlow.src.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace EstateFlow.src.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            await context.Database.MigrateAsync();

            await SeedUsersAsync(context);
            Dictionary<string, Developer> developers = await SeedDevelopersAsync(context);
            await SeedPropertiesAndInitialPurchaseAsync(context, developers);
        }

        private static async Task SeedUsersAsync(AppDbContext context)
        {
            User[] starterUsers =
            {
                new SystemAdmin("A001", "System Administrator"),
                new Owner("U001", "Ahmed Hassan"),
                new Buyer("U002", "Mariam Ali")
            };

            HashSet<string> existingIds = (await context.Users
                .Select(u => u.UserId)
                .ToListAsync())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            List<User> missingUsers = starterUsers
                .Where(u => !existingIds.Contains(u.UserId))
                .ToList();

            if (missingUsers.Count > 0)
            {
                await context.Users.AddRangeAsync(missingUsers);
                await context.SaveChangesAsync();
            }
        }

        private static async Task<Dictionary<string, Developer>> SeedDevelopersAsync(AppDbContext context)
        {
            string[] starterDeveloperNames =
            {
                "Nile Homes",
                "Horizon Developments",
                "West Cairo Properties",
                "Mediterranean Estates",
                "Business Districts",
                "City Retail Group"
            };

            List<Developer> existingDevelopers = await context.Developers.ToListAsync();
            HashSet<string> existingNames = existingDevelopers
                .Select(d => d.Name)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            List<Developer> missingDevelopers = starterDeveloperNames
                .Where(name => !existingNames.Contains(name))
                .Select(name => new Developer(name))
                .ToList();

            if (missingDevelopers.Count > 0)
            {
                await context.Developers.AddRangeAsync(missingDevelopers);
                await context.SaveChangesAsync();
                existingDevelopers.AddRange(missingDevelopers);
            }

            return existingDevelopers.ToDictionary(d => d.Name, StringComparer.OrdinalIgnoreCase);
        }

        private static async Task SeedPropertiesAndInitialPurchaseAsync(
            AppDbContext context,
            Dictionary<string, Developer> developers)
        {
            bool hasAnyProperties = await context.Properties
                .IgnoreQueryFilters()
                .AnyAsync();

            if (hasAnyProperties)
                return;

            Villa soldVilla = new(new PropertyDetails
            {
                Id = "DEMO-V001",
                Name = "New Cairo Family Villa",
                Address = "Fifth Settlement, New Cairo, Egypt",
                TotalCost = 11500000m,
                AmountSpent = 3000000m,
                Developer = developers["Horizon Developments"],
                OwnerId = "U001",
                Description = "Villa listing in Fifth Settlement, New Cairo.",
                Status = PropertyStatus.Sold
            }, gardenArea: 250m);

            Property[] starterProperties =
            {
                new Apartment(new PropertyDetails
                {
                    Id = "DEMO-A001",
                    Name = "Zamalek Courtyard Apartment",
                    Address = "Zamalek, Cairo, Egypt",
                    TotalCost = 4200000m,
                    AmountSpent = 1200000m,
                    Developer = developers["Nile Homes"],
                    OwnerId = "U001",
                    Description = "Apartment listing in Zamalek, Cairo."
                }, floorNumber: 3),

                soldVilla,

                new Duplex(new PropertyDetails
                {
                    Id = "DEMO-D001",
                    Name = "Sheikh Zayed Garden Duplex",
                    Address = "Sheikh Zayed City, Giza, Egypt",
                    TotalCost = 7800000m,
                    AmountSpent = 2300000m,
                    Developer = developers["West Cairo Properties"],
                    OwnerId = "U001",
                    Description = "Duplex listing in Sheikh Zayed City, Giza."
                }, upperFloorArea: 110m),

                new Penthouse(new PropertyDetails
                {
                    Id = "DEMO-P001",
                    Name = "Alexandria Corniche Penthouse",
                    Address = "San Stefano, Alexandria, Egypt",
                    TotalCost = 9600000m,
                    AmountSpent = 4100000m,
                    Developer = developers["Mediterranean Estates"],
                    OwnerId = "U001",
                    Description = "Penthouse listing in San Stefano, Alexandria."
                }, terraceArea: 90m),

                new Office(new PropertyDetails
                {
                    Id = "DEMO-O001",
                    Name = "Smart Village Office Suite",
                    Address = "Smart Village, 6th of October City, Giza, Egypt",
                    TotalCost = 5250000m,
                    AmountSpent = 1750000m,
                    Developer = developers["Business Districts"],
                    OwnerId = "U001",
                    Description = "Office suite listing in Smart Village, Giza."
                }, deskCapacity: 40),

                new RetailShop(new PropertyDetails
                {
                    Id = "DEMO-R001",
                    Name = "Downtown Cairo Retail Unit",
                    Address = "Talaat Harb Square, Downtown Cairo, Egypt",
                    TotalCost = 3150000m,
                    AmountSpent = 900000m,
                    Developer = developers["City Retail Group"],
                    OwnerId = "U001",
                    Description = "Retail shop listing in Downtown Cairo."
                }, frontageWidth: 8m),

                new Apartment(new PropertyDetails
                {
                    Id = "DEMO-A002",
                    Name = "Maadi Garden Apartment",
                    Address = "Degla, Maadi, Cairo, Egypt",
                    TotalCost = 3650000m,
                    AmountSpent = 1460000m,
                    Developer = developers["Nile Homes"],
                    OwnerId = "U001",
                    Description = "Apartment listing in Degla, Maadi, Cairo."
                }, floorNumber: 5),

                new Villa(new PropertyDetails
                {
                    Id = "DEMO-V002",
                    Name = "October Green Villa",
                    Address = "6th of October City, Giza, Egypt",
                    TotalCost = 9850000m,
                    AmountSpent = 3450000m,
                    Developer = developers["Horizon Developments"],
                    OwnerId = null,
                    Description = "Villa listing in 6th of October City, Giza."
                }, gardenArea: 180m),

                new Duplex(new PropertyDetails
                {
                    Id = "DEMO-D002",
                    Name = "Mansoura Family Duplex",
                    Address = "Mansoura, Dakahlia, Egypt",
                    TotalCost = 5400000m,
                    AmountSpent = 1900000m,
                    Developer = developers["West Cairo Properties"],
                    OwnerId = null,
                    Description = "Duplex listing in Mansoura, Dakahlia."
                }, upperFloorArea: 95m),

                new Penthouse(new PropertyDetails
                {
                    Id = "DEMO-P002",
                    Name = "Hurghada Marina Penthouse",
                    Address = "Hurghada Marina, Red Sea, Egypt",
                    TotalCost = 7250000m,
                    AmountSpent = 2175000m,
                    Developer = developers["Mediterranean Estates"],
                    OwnerId = null,
                    Description = "Penthouse listing in Hurghada Marina."
                }, terraceArea: 75m),

                new Office(new PropertyDetails
                {
                    Id = "DEMO-O002",
                    Name = "New Capital Business Office",
                    Address = "Central Business District, New Capital, Egypt",
                    TotalCost = 6800000m,
                    AmountSpent = 2800000m,
                    Developer = developers["Business Districts"],
                    OwnerId = null,
                    Description = "Office suite listing in the New Administrative Capital."
                }, deskCapacity: 60),

                new RetailShop(new PropertyDetails
                {
                    Id = "DEMO-R002",
                    Name = "Luxor Market Retail Unit",
                    Address = "Tourist Market Street, Luxor, Egypt",
                    TotalCost = 2450000m,
                    AmountSpent = 735000m,
                    Developer = developers["City Retail Group"],
                    OwnerId = null,
                    Description = "Retail shop listing in Luxor."
                }, frontageWidth: 6m)
            };

            await context.Properties.AddRangeAsync(starterProperties);

            Buyer? defaultBuyer = await context.Users
                .OfType<Buyer>()
                .FirstOrDefaultAsync(b => b.UserId == "U002");

            if (defaultBuyer != null)
            {
                Purchase initialPurchase = new(
                    soldVilla,
                    defaultBuyer,
                    new DateTime(2026, 12, 15, 10, 0, 0, DateTimeKind.Utc));
                await context.Purchases.AddAsync(initialPurchase);
            }

            await context.SaveChangesAsync();
        }
    }
}