namespace BankAtm
{
    class Program
    {
        static void Main(string[] args)
        {
            decimal openingBalance = 15000;
            int PIN = 1234;
            int attempts = 3;
            bool OK = false;

            for (int i = 0; i < 3; i++)
            {
                Console.Write("Enter your PIN: ");
                bool isValid = int.TryParse(Console.ReadLine(), out int input);

                if (isValid && input == PIN)
                {
                    OK = true;
                    break;
                }

                attempts--;
                Console.WriteLine($"Incorrect PIN. You have {attempts} attempts left.");
            }

            if (OK)
            {
                while (true)
                {
                    Console.WriteLine("1. Check Balance   2. Withdraw Cash   3. Deposit Cash   4. Exit");
                    Console.Write("Choose: ");
                    bool isValidChoice = int.TryParse(Console.ReadLine(), out int choice);

                    if (isValidChoice && choice >= 1 && choice <= 4)
                    {
                        if (choice == 1)
                        {
                            Console.WriteLine("Check Balance");
                        }
                        else if (choice == 2)
                        {
                            Console.WriteLine("Withdraw Cash");
                        }
                        else if (choice == 3)
                        {
                            Console.WriteLine("Deposit Cash");
                        }
                        else
                        {
                            Console.WriteLine("Thank you for using our ATM. Goodbye!");
                            return;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice. Please select a valid option.");
                    }
                }
            }
            else
            {
                Console.WriteLine("Access blocked");
            }
        }
    }
}