// Loops in c#
public class Loops
{
    public static void Main()
    {
        // * If Else Loop
        int age = 24;
        if (age < 18)
        {
            Console.WriteLine("You are a minor.");
        }
        else if (age >= 18 && age < 65)
        {
            Console.WriteLine("You are an adult.");
        }
        else
        {
            Console.WriteLine("You are a senior.");
        }


        Console.Write("Information based on user age: ");
        string? ageStr = Console.ReadLine();
        int userAge = Convert.ToInt32(ageStr);
        bool isBanned = true;
        if (userAge < 18 && isBanned)
        {
            Console.WriteLine("You are a minor. You are not allowed to drive");
        }
        else if (age >= 18 && age < 65 || !isBanned)
        {
            Console.WriteLine("You are an adult. You are allowed to drive");
        }
        else
        {
            Console.WriteLine("You are a senior. You should not try to drive");
        }
    }
}