namespace week8task2;

public class FileResource : Resource, IDisposable
{
    public FileResource(string name) : base(name) { }
    
    public override void Open()
    {
        if (!IsOpen)
        {
            IsOpen = true;
            Console.WriteLine($"file {Name} is opened");
            
        }
        
    }
    
    public override void Close()
    {
        if (IsOpen)
        {
            IsOpen = false;
            Console.WriteLine($"file {Name} is closed");
            
        }
        
    }
    
    public void Dispose()
    {
        Close();
        Console.WriteLine($"File {Name} disposed.");
        
    }
    
}