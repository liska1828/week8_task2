namespace week8task2;

class Program
{
    static void Main()
    {
        Point p1 = new Point { X = 1, Y = 2 };
        Point p2 = p1;
        p2.X = 10;

        Console.WriteLine("struct demo (value type):");
        p1.Print();
        p2.Print();

        Console.WriteLine();

        PointRef r1 = new PointRef { X = 1, Y = 2 };
        PointRef r2 = r1;
        r2.X = 10;

        Console.WriteLine("class demo (reference type):");
        r1.Print();
        r2.Print();

        Console.WriteLine();

        Console.WriteLine("boxing demo:");
        BoxingTester.Test();
    }
}