namespace week8task2;

public class BoxingTester
{
    public static void Test()
    {
        int a = 10;
        Console.WriteLine($"original int a: {a}");

        
        object b = a; 
        Console.WriteLine($"boxed object b: {b}");

        
        int c = (int)b; 
        Console.WriteLine($"unboxed int c: {c}");
        
    }
    
}