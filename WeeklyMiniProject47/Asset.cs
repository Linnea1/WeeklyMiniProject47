
class Asset
{
    
    public Asset() { }

    public Asset(string brand, int price, DateTime purchaseDate)
    {
        Brand = brand;
        Price = price;
        PurchaseDate = purchaseDate;
    }

    public int Id { get; set; }
    public string Brand { get; set; }
    public int Price { get; set; } 

    public DateTime PurchaseDate { get; set; }
}

class Phone : Asset { }

class Computer : Asset { }
