// Install-Package Microsoft.EntityFrameworkCore
// Install-Package Microsoft.EntityFrameworkCore.SqlServer
// Install-Package Microsoft.EntityFrameworkCore.Tools
// Add-Migration Intial
// Update-Database

using Microsoft.EntityFrameworkCore;

VehicleContext db = new VehicleContext();

SeedData();

Menu();

static void Menu()
{
    while (true)
    {
        ShowMenuOptions();
        var input = Console.ReadLine();
        switch (input)
        {
            case "1":
                AssetOperations.ViewAssets();
                break;
            case "2":
                AssetOperations.CreateAsset();
                break;
            case "3":
                AssetOperations.EditAsset();
                break;
            case "4":
                AssetOperations.DeleteAsset();
                break;
            default:
                Console.WriteLine("Invalid option. Please try again.");
                break;
        }
    }
}

static void ShowMenuOptions()
{
    Console.WriteLine("Asset Management Menu:");
    Console.WriteLine("1. View Assets");
    Console.WriteLine("2. Create Asset");
    Console.WriteLine("3. Edit Asset");
    Console.WriteLine("4. Delete Asset");
    Console.Write("Select an option (1-4): ");
}

void SeedData()
{
    if (!db.Assets.Any())
    {
        var phone1 = new Phone
        {
            Brand = "Apple",
            Price = 9999,
            PurchaseDate = new DateTime(2024, 6, 1),
        };
        var phone2 = new Phone
        {
            Brand = "Samsung",
            Price = 7990,
            PurchaseDate = new DateTime(2023, 11, 15),
        };

        var computer1 = new Computer
        {
            Brand = "Dell",
            Price = 12000,
            PurchaseDate = new DateTime(2022, 3, 10),
        };
        var computer2 = new Computer
        {
            Brand = "Lenovo",
            Price = 9500,
            PurchaseDate = new DateTime(2025, 1, 5),
        };

        db.AddRange(phone1, phone2, computer1, computer2);
        db.SaveChanges();
    }
}



class VehicleContext : DbContext
{
    public DbSet<Asset> Assets { get; set; }
    public DbSet<Phone> Phones { get; set; }
    public DbSet<Computer> Computers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            @"Server=localhost;Database=AssetTracking;Trusted_Connection=True;TrustServerCertificate=True;"
        );
    }
}
