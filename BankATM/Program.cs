namespace BankAtm
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1.1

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
                Console.WriteLine("Access granted");
            }
            else
            {
                Console.WriteLine("Access blocked");
            }
        }
    }
}