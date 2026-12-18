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

            decimal maxDeposit = 20000;
            decimal totalDeposited = 0;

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
                            Console.WriteLine($"Balance: {balance} EGP");
                        }
                        else if (choice == 2)
                        {
                            Console.Write("Amount to withdraw: ");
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
                            Console.Write("How many banknotes do you have: ");
                            bool isValidCount = int.TryParse(Console.ReadLine(), out int noteCount);

                            if (isValidCount && noteCount > 0)
                            {
                                decimal depositAmount = 0;
                                int accepted200 = 0;
                                int accepted100 = 0;

                                for (int i = 0; i < noteCount; i++)
                                {
                                    Console.Write("Enter banknote value (100 or 200): ");
                                    bool isValidNote = int.TryParse(Console.ReadLine(), out int noteValue);

                                    if (isValidNote && (noteValue == 100 || noteValue == 200))
                                    {
                                        if (depositAmount + noteValue > maxDeposit)
                                        {
                                            Console.WriteLine($"Deposit limit of {maxDeposit} EGP reached");
                                            break;
                                        }

                                        depositAmount += noteValue;

                                        if (noteValue == 200)
                                        {
                                            accepted200++;
                                        }
                                        else
                                        {
                                            accepted100++;
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Invalid banknote value. Please enter either 100 or 200.");
                                    }
                                }

                                if (depositAmount > 0)
                                {
                                    balance += depositAmount;
                                    notes200 += accepted200;
                                    notes100 += accepted100;
                                    totalDeposited += depositAmount;
                                    Console.WriteLine($"Deposit accepted: {depositAmount} EGP");
                                }
                                else
                                {
                                    Console.WriteLine("No deposit was made");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Invalid number of banknotes entered");
                            }
                        }
                        else
                        {
                            Console.WriteLine("===== SESSION SUMMARY =====");
                            Console.WriteLine($"Opening balance : {openingBalance:N2} EGP");
                            Console.WriteLine($"Total withdrawn : {totalWithdrawn:N2} EGP");
                            Console.WriteLine($"Total deposited : {totalDeposited:N2} EGP");
                            Console.WriteLine($"Final balance   : {balance:N2} EGP");

                            if (balance > openingBalance)
                            {
                                Console.WriteLine("Balance status  : Increased");
                            }
                            else if (balance < openingBalance)
                            {
                                Console.WriteLine("Balance status  : Decreased");
                            }
                            else
                            {
                                Console.WriteLine("Balance status  : Unchanged");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice. Please select a valid option");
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
