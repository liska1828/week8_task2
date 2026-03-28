namespace week8task2;
class Program
{
    static void Main()
    {
        var container = new DataContainer<DataItem>();
        
        for (int i = 0; i < 10000; i++)
        {
            var item = new DataItem
            {
                Id = $"item-{i}",
                Payload = new byte[1024]
                
            };
            container.AddItem(item);
            
        }

        Console.WriteLine($"Total size before GC: {container.GetTotalSize()} bytes");

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        Console.WriteLine("GC.Collect() was called.\n");

        Console.WriteLine($"Total size after GC: {container.GetTotalSize()} bytes");

        Console.WriteLine("\nExplanation:");
        Console.WriteLine("Об'єкти все ще знаходяться в контейнері, тому їхній розмір не змінився після виклику GC.");
        Console.WriteLine("GC звільняє лише об'єкти, до яких немає посилань.");
    }
    
}