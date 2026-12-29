
string PIN = "";
int choice = 0;
int attempts = 3;

decimal balance = 15000.00m;

while (true)
{
    Console.WriteLine("Enter PIN:");
    PIN = Console.ReadLine();

    if (PIN != "1234")
    {
        attempts--;
        Console.WriteLine($"Wrong PIN. Attempts left: {attempts}");
        if (attempts == 0)
        {
            Console.WriteLine("Your account is blocked.");
            return;
        }
        continue;
    }
    if (PIN == "1234")
    {
        Console.WriteLine("1. Check Balance 2. Withdraw Cash 3. Deposit Cash 4. Exit");
        Console.WriteLine("Choose: ");

        choice = Convert.ToInt32(Console.ReadLine());
        if (choice == 1)
        {
            
        }
        else if (choice == 2)
        {
            
        }
        else if (choice == 3)
        {
            
        }
        else if (choice == 4)
        {
            Console.WriteLine("Exiting...");

        }
        else
        {
            Console.WriteLine("Invalid choice. Please try again."); 
            continue;
        }
    }
}

