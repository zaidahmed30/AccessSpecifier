//Case 1: Consuming members of a class from same class.
public class Program
{
    private void Test1()
    {
        Console.WriteLine("Private Method called.");
    }
    internal void Test2()
    {
        Console.WriteLine("Internal Method called.");
    }
    protected void Test3()
    {
        Console.WriteLine("Protected Method called.");
    }
    protected internal void Test4()
    {
        Console.WriteLine("Protected Internal Method called.");
    }
    public void Test5()
    {
        Console.WriteLine("Public Method called.");
    }
    static void Main()
    {
    //    Program p = new Program();
    //    p.Test1();p.Test2();p.Test3();p.Test4();p.Test5();
    }
}
