public abstract class ElectronicDevice
{
  
    private string brand;
    private double price;

   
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
            if (value <= 0)
                throw new ArgumentException("Price must be greater than zero.");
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
public class Laptop : ElectronicDevice
{
  
    public Laptop(string brand, double price) : base(brand, price)
    {
    }

 
    public void TurnOnBattery()
    {
        Console.WriteLine("Laptop battery is now ON.");
    }

 
    public override void ShowInfo()
    {
        Console.WriteLine($"Laptop Brand: {Brand}, Price: {Price}");
    }
}
public class Smartphone : ElectronicDevice
{
    
    public Smartphone(string brand, double price) : base(brand, price)
    {
    }

  
    public void EnableCamera()
    {
        Console.WriteLine("Smartphone camera enabled.");
    }

   
    public override void ShowInfo()
    {
        Console.WriteLine($"Smartphone Brand: {Brand}, Price: {Price}");
    }
}

public class ElectronicsStore
{
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    
    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine($"{device.Brand} added to the store.");
    }

   
    public void RemoveDevice(ElectronicDevice device)
    {
        if (devices.Remove(device))
            Console.WriteLine($"{device.Brand} removed from the store.");
        else
            Console.WriteLine("Device not found in store.");
    }

    
    public void ShowAllDeviceDetails()
    {
        Console.WriteLine(" Device Information in Store");

        foreach (var device in devices)
        {
            device.ShowInfo();   

            
            if (device is Laptop laptop)
            {
                laptop.TurnOnBattery();
            }
            else if (device is Smartphone phone)
            {
                phone.EnableCamera();
            }

            Console.WriteLine("");
        }
    }
}
class Task5
{
    static void Main(string[] args)
    {
        
        ElectronicsStore store = new ElectronicsStore();

       
        Laptop laptop = new Laptop("Dell", 85000);
        Smartphone phone = new Smartphone("Samsung", 45000);

        
        store.AddDevice(laptop);
        store.AddDevice(phone);

       
        store.ShowAllDeviceDetails();

        Console.ReadLine();
    }
}
