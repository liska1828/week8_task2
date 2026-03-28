namespace week8task2;

class Program
{
    static void Main()
    {
        
        var file = new FileResource("hw.txt");
        var network = new NetworkResource("API.kse.public");
        var manager = new ResourceManager<Resource>();
        
        manager.Add(file);
        manager.Add(network);
        manager.OpenAll();
        
        using (var tempFile = new FileResource("temp.txt"))
        {
            tempFile.Open();
        }
        
        manager.CloseAll();

        Console.WriteLine("done");
        
    }
    
}
