namespace Beep
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.Beep(250, 500);

            string userInput = "hello";

            Console.WriteLine("Please Type Some Text");
            userInput = Console.ReadLine();

            Console.WriteLine($"You Entered: \"{userInput}\""); //formatted string
            Console.WriteLine("You entered: " + "\"" + userInput + "\""); //concatinated string

            //Pause before closing program
            Console.Read();
        }
    }
}
