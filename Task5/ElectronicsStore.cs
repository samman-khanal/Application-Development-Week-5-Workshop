public class ElectronicsStore
{
    private List<ElectronicDevice> electronicDevices = new List<ElectronicDevice>();
    public void AddDevice(ElectronicDevice device)
    {
        electronicDevices.Add(device);
    }
    public void RemoveDevice(ElectronicDevice device)
    {
        electronicDevices.Remove(device);
    }
    public void ShowAllDeviceDetails()
    {
        foreach (ElectronicDevice electronicDevice in electronicDevices)
        {
            electronicDevice.ShowInfo();

            if (electronicDevice is Laptop laptop)
            {
                laptop.TurnOnBattery();
            }
            else if (electronicDevice is Smartphone smartphone)
            {
                smartphone.EnableCamera();
            }
            Console.WriteLine();
        }
    }
}
