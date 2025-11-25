public class Printer
{
  
    public void Print(string message)
    {
        Console.WriteLine("Message: " + message);
    }

  
    public void Print(int number)
    {
        Console.WriteLine("Number: " + number);
    }

   
    public void Print(string message, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(message);
        }
    }
}
class Task3
{
    static void Main(string[] args)
    {
        Printer printer = new Printer();

 
        printer.Print("Hello World!");
        printer.Print(12345);
        printer.Print("Repeated Message", 3);

        Console.ReadLine();
    }
}
