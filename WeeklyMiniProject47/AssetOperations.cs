static class AssetOperations
{
    public static void ViewAssets()
    {
        using var db = new VehicleContext();
        var assets = db.Assets.ToList();

        Console.WriteLine(
            $"{"Id".PadRight(5)} | "
                + $"{"Brand".PadRight(10)} | "
                + $"{"Asset Type".PadRight(20)} | "
                + $"{"Price".PadRight(10)} | "
                + $"Purchased"
        );

        foreach (var a in assets)
        {
            var id = a.Id.ToString().PadRight(5);
            var brand = a.Brand.ToString().PadRight(10);
            var type = a.GetType().Name.PadRight(20);
            var price = a.Price.ToString().PadRight(10);
            var purchased = a.PurchaseDate.ToString("d");

            Console.WriteLine($"{id} | {brand} | {type} | {price} | {purchased}");
        }
    }

    public static void CreateAsset()
    {
        Console.Write("Type (1) Phone (2) Computer: ");
        var typeInput = Console.ReadLine()?.Trim();

        Asset asset;

        if (typeInput == "2")
        {
            asset = new Computer();
        }
        else
        {
            asset = new Phone();
        }

        Console.Write("Brand: ");
        asset.Brand = Console.ReadLine() ?? string.Empty;

        Console.Write("Price: ");
        if (int.TryParse(Console.ReadLine(), out var price))
            asset.Price = price;
        else
        {
            Console.WriteLine("Invalid price.");
            return;
        }

        Console.Write("Purchase date (YYYY-MM-DD): ");
        if (DateTime.TryParse(Console.ReadLine(), out var dt))
            asset.PurchaseDate = dt;
        else
        {
            Console.WriteLine("Invalid date.");
            return;
        }

        using var db = new VehicleContext();
        db.Add(asset);
        db.SaveChanges();
        Console.WriteLine("New asset created!");
    }

    public static void EditAsset()
    {
        ViewAssets();
        Console.Write("Enter asset Id to edit: ");
        if (!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Invalid id.");
            return;
        }

        using var db = new VehicleContext();
        var asset = db.Assets.Find(id);
        if (asset == null)
        {
            Console.WriteLine("Asset not found.");
            return;
        }

        Console.WriteLine($"Editing {asset.Id}: {asset.Brand} ({asset.GetType().Name})");

        Console.Write($"Brand ({asset.Brand}): ");
        var input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input))
            asset.Brand = input;

        Console.Write($"Price ({asset.Price}): ");
        input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input) && int.TryParse(input, out var p))
            asset.Price = p;

        Console.Write($"PurchaseDate ({asset.PurchaseDate:d}): ");
        input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input) && DateTime.TryParse(input, out var d))
            asset.PurchaseDate = d;

        db.Update(asset);
        db.SaveChanges();
        Console.WriteLine("Asset updated.");
    }

    public static void DeleteAsset()
    {
        Console.Write("Enter asset Id to delete: ");
        if (!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Invalid id.");
            return;
        }

        using var db = new VehicleContext();
        var asset = db.Assets.Find(id);
        if (asset == null)
        {
            Console.WriteLine("Asset not found.");
            return;
        }

        db.Remove(asset);
        db.SaveChanges();
        Console.WriteLine("Asset deleted.");
    }
}
