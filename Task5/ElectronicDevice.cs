public abstract class ElectronicDevice
{
    private string? brand;
    public double price;
    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }
    public double Price
    {
        get { return price; }
        set
        {
            if (value <= 0) throw new Exception("Price must be positive and greater than zero.");
            price = value;
        }
    }

    public ElectronicDevice(string brand, double price)
    {
        Brand = brand;
        Price = price;
    }
    public abstract void ShowInfo();
}
