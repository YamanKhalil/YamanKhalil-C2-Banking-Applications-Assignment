
string PIN = "";
int choice = 0;
int attempts = 3;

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
    }
}
