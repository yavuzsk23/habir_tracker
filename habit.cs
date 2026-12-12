
class Program
{
    static void Main()
    {
        Console.Write("study? (yes, no) ");
        string german = Console.ReadLine();

        Console.Write("sorking? (yes, no)");
        string english = Console.ReadLine();

        Console.Write("Coding Completed? (yes, no) ");
        string coding = Console.ReadLine();

        int completed = 0;

        if (german == "yes") completed++;
        if (english == "yes") completed++;
        if (coding == "yes") completed++;

        Console.WriteLine("Cfinal habbits " + completed + "/3");
    }
}
