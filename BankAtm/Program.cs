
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
            Console.WriteLine($"Your balance is: {balance} EGP");
        }
        else if (choice == 2)
        {
            Console.WriteLine("Amount to withdraw: ");

            decimal withdrawAmount = Convert.ToDecimal(Console.ReadLine());
            decimal dailyWithdrawn = 0.00m;
            decimal buket = 0.00m;
            int banknotes200 = 20;
            int banknotes100 = 30;

            int withrdrawnbanknotes200 = 0;
            int withrdrawnbanknotes100 = 0;

            if (withdrawAmount < 100)
            {
                Console.WriteLine("Rejected: Amount should be at least 100 EGP.");
                continue;
            }
            else if (withdrawAmount > 5000)
            {
                Console.WriteLine("Rejected: Amount should not exceed 5,000 EGP.");
                continue;
            }
            else if (withdrawAmount % 100 != 0)
            {
                Console.WriteLine("Rejected: Please enter an amount in multiples of 100.");
                continue;
            }
            else if(dailyWithdrawn + withdrawAmount > 10000)
            {
                Console.WriteLine("Rejected: Daily withdrawal limit exceeded.");
                continue;
            }
            else if (withdrawAmount > balance)
            {
                Console.WriteLine("Rejected: Insufficient funds.");
                continue;
            }
            else
            {
                withrdrawnbanknotes200 = (int)(withdrawAmount / 200);

                if (withrdrawnbanknotes200 <= banknotes200)
                {
                    banknotes200 -= withrdrawnbanknotes200;
                    buket += withrdrawnbanknotes200 * 200;
                }
                else
                {
                    withrdrawnbanknotes200 = banknotes200;
                    banknotes200 = 0;
                    buket += withrdrawnbanknotes200 * 200;
                }
                if (buket < withdrawAmount)
                {
                    withrdrawnbanknotes100 = (int)((withdrawAmount - buket) / 100);
                    if (withrdrawnbanknotes100 <= banknotes100)
                    {
                        banknotes100 -= withrdrawnbanknotes100;
                        buket += withrdrawnbanknotes100 * 100;
                    }
                    else
                    {
                        withrdrawnbanknotes100 = banknotes100;
                        banknotes100 = 0;
                        buket += withrdrawnbanknotes100 * 100;
                    }
                }
                if (buket < withdrawAmount)
                {
                    Console.WriteLine("Rejected: ATM does not have enough banknotes to accept this request.");
                    buket = 0;
                    withrdrawnbanknotes200 = 20;
                    withrdrawnbanknotes100 = 30;
                }
                else
                {
                    balance -= withdrawAmount;
                    dailyWithdrawn += withdrawAmount;
                    Console.WriteLine($"Withdrawal successful. Your new balance is: {balance} EGP \n" +
                        $"your daily withdrawal amount is: {dailyWithdrawn} EGP");

                    Console.WriteLine($"Take: {withrdrawnbanknotes200} x 200, {withrdrawnbanknotes100} x 100");
                }
            }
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

