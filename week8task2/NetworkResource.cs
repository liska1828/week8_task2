namespace week8task2;

public class NetworkResource : Resource, IDisposable
{
    
    public NetworkResource(string name) : base(name) { }

    public override void Open()
    {
        if (!IsOpen)
        {
            IsOpen = true;
            Console.WriteLine($"network {Name} is connected");
            
        }
        
    }

    public override void Close()
    {
        if (IsOpen)
        {
            IsOpen = false;
            Console.WriteLine($"network {Name} is disconnected");
            
        }
        
    }

    public void Dispose()
    {
        Close();
        Console.WriteLine($"network {Name} is disposed");
        
    }
 
}