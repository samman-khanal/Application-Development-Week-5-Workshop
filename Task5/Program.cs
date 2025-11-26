public class Program
{
    public static void Main(string[] args)
    {
        ElectronicsStore electronicsStore = new ElectronicsStore();

        Laptop laptop = new Laptop("MacBook Air M4", 167990);
        Smartphone smartphone = new Smartphone("Samsung Galaxy A35", 45990);

        electronicsStore.AddDevice(laptop);
        electronicsStore.AddDevice(smartphone);

        electronicsStore.ShowAllDeviceDetails();
    }
}
