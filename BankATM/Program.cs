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


            decimal minimumWithdrawal = 100;
            decimal maximumWithdrawal = 5000;
            decimal dailyLimit = 10000;
            decimal balance = 15000;
            decimal totalWithdrawn = 0;
            int notes200 = 20;
            int notes100 = 30;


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
                            Console.WriteLine("Amount to withdraw:");
                            bool isValidAmount = decimal.TryParse(Console.ReadLine(), out decimal amount);

                            if (isValidAmount && amount > 0 && amount % 100 == 0)
                            {
                                if (amount < minimumWithdrawal)
                                {
                                    Console.WriteLine($"Amount is less than the minimum withdrawal limit of {minimumWithdrawal}");
                                }
                                else if (amount > maximumWithdrawal)
                                {
                                    Console.WriteLine($"Amount exceeds the maximum withdrawal limit of {maximumWithdrawal}");
                                }
                                else if (amount > balance)
                                {
                                    Console.WriteLine("Not enough balance");
                                }
                                else if (totalWithdrawn + amount > dailyLimit)
                                {
                                    Console.WriteLine($"Daily withdrawal limit of {dailyLimit} exceeded");
                                }
                                else
                                {
                                   int requiredNotes200 = (int)(amount / 200);
                                 if (requiredNotes200 > notes200)
                                 {
                                     requiredNotes200 = notes200;
                                 }

                                 int requiredNotes100 = (int)((amount - requiredNotes200 * 200) / 100);

                                if (requiredNotes100 > notes100)
                               {
                                 Console.WriteLine("The ATM cannot dispense this exact amount");
                               }
                               else
                                {
                                      notes200 -= requiredNotes200;
                                      notes100 -= requiredNotes100;
                                      balance -= amount;
                                      totalWithdrawn += amount;
                                 Console.WriteLine($"Take: {requiredNotes200} x 200, {requiredNotes100} x 100");
                                 }
                                }
                            }
                            else
                            {
                                Console.WriteLine("Invalid amount entered");
                            }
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