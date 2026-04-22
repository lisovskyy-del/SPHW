using MainProgram.Levels;

namespace MainProgram;

class Program
{
    public static void Main(string[] args)
    {
        try
        {
            while (true)
            {
                Console.WriteLine("\nChoose level: ");
                Console.WriteLine("1. Level 1");
                Console.WriteLine("2. Level 2 & 3");
                Console.WriteLine("0. Exit");
                string? input = InputHelpers.StringInput("\nYour choice: ");

                if (int.TryParse(input, out int userChoice))
                {
                    if (userChoice == 0)
                    {
                        Console.WriteLine("\nExitting...");
                        return;
                    }
                    else if (userChoice == 1)
                    {
                        Level1.Run();
                    }
                    else if (userChoice == 2)
                    {
                        Level2And3.Run();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex}");
            return;
        }
    }
}