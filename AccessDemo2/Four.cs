namespace AccessDemo2
{
    public class Four : AccessDemo1.Program
    {
        //Case 4: Consuming members of a class from a child class in the different project.

        static void Main()
        {
            Four f = new Four();
            f.Test3();f.Test4();f.Test5();
        }
    }
}
