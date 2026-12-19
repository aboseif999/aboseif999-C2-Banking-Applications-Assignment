namespace SmartLoanManagement
{
    class Program
    {


        static void Main(string[] args)
        {
            Console.Write("Application date (DD/MM/YYYY): ");
            DateTime applicationDate = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", null);

            Console.Write("Full name: ");
            string fullName = Console.ReadLine();

            Console.Write("National ID: ");
            string nationalId = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Date of birth (DD/MM/YYYY): ");
            DateTime dateOfBirth = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", null);

            Console.Write("Employment start date (DD/MM/YYYY): ");
            DateTime employmentStart = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", null);

            Console.Write("Monthly net income: ");
            decimal income = decimal.Parse(Console.ReadLine());

            Console.Write("Monthly living expenses: ");
            decimal expenses = decimal.Parse(Console.ReadLine());

            Console.Write("Existing monthly debt payments: ");
            decimal existingDebt = decimal.Parse(Console.ReadLine());

            Console.Write("Requested amount: ");
            decimal requestedAmount = decimal.Parse(Console.ReadLine());

            Console.Write("Duration in months: ");
            int durationMonths = int.Parse(Console.ReadLine());

            Console.Write("Annual interest rate: ");
            decimal annualRate = decimal.Parse(Console.ReadLine());

          //validation checks
            if (nationalId.Length != 14)
            {
                Console.WriteLine("Error: National identification number must contain exactly 14 digits.");
                return;
            }

            if (dateOfBirth > applicationDate)
            {
                Console.WriteLine("Error: Date of birth cannot be in the future.");
                return;
            }

            if (employmentStart > applicationDate)
            {
                Console.WriteLine("Error: Employment start date cannot be in the future.");
                return;
            }

            if (employmentStart < dateOfBirth)
            {
                Console.WriteLine("Error: Employment start date cannot be earlier than the date of birth.");
                return;
            }

            if (income <= 0)
            {
                Console.WriteLine("Error: Monthly net income must be greater than zero.");
                return;
            }

            if (expenses < 0)
            {
                Console.WriteLine("Error: Monthly living expenses cannot be negative.");
                return;
            }

            if (existingDebt < 0)
            {
                Console.WriteLine("Error: Existing monthly debt payments cannot be negative.");
                return;
            }

            if (requestedAmount <= 0)
            {
                Console.WriteLine("Error: Requested financing amount must be greater than zero.");
                return;
            }

            if (durationMonths <= 0)
            {
                Console.WriteLine("Error: Financing duration must be greater than zero.");
                return;
            }

            if (annualRate < 0)
            {
                Console.WriteLine("Error: Annual interest rate cannot be negative.");
                return;
            }

        // Clean values for the report
        
        string cleanName = fullName.Trim();
        string formattedName = "";
        bool newWord = true;

     for (int i = 0; i < cleanName.Length; i++)
     {
         char c = cleanName[i];

         if (c == ' ')
         {
             formattedName += " ";
             newWord = true;
         }
         else if (newWord)
         {
             formattedName += char.ToUpper(c);
             newWord = false;
         }
         else
         {
             formattedName += char.ToLower(c);
         }
      }

       string cleanEmail = email.Trim().ToLower();
       int x = cleanEmail.IndexOf('@');
       string provider = cleanEmail.Substring(x + 1);

       string cleanNationalId = "**********"+nationalId.Substring(10);

       string reference = "LN-" + applicationDate.ToString("yyyyMMdd") + "-" + nationalId.Substring(10);

                int age = applicationDate.Year - dateOfBirth.Year;
            if (applicationDate.Month < dateOfBirth.Month || (applicationDate.Month == dateOfBirth.Month && applicationDate.Day < dateOfBirth.Day))
            {
                age--;
            }

            int employmentMonths = (applicationDate.Year - employmentStart.Year) * 12 + (applicationDate.Month - employmentStart.Month);
            if (applicationDate.Day < employmentStart.Day)
            {
                employmentMonths--;
            }


        decimal monthlyRate = annualRate / 12 / 100;
        decimal reducingInstallment;

          if (monthlyRate == 0)
          {
                 reducingInstallment = requestedAmount / durationMonths;
          }
          else
           {
                decimal factor = (decimal)Math.Pow((double)(1 + monthlyRate), durationMonths);
                reducingInstallment = requestedAmount * monthlyRate * factor / (factor - 1);
            }

        reducingInstallment = Math.Round(reducingInstallment, 2, MidpointRounding.AwayFromZero);
        

         decimal disposableBefore = income - expenses - existingDebt;
         decimal currentRatio = existingDebt / income * 100;
         decimal totalDebtAfter = existingDebt + reducingInstallment;
         decimal updatedRatio = totalDebtAfter / income * 100;
         decimal remainingIncome = income - expenses - totalDebtAfter;     

        

        decimal flatTotalInterest = requestedAmount * annualRate / 100 * durationMonths / 12;
        decimal flatInstallment = (requestedAmount + flatTotalInterest) / durationMonths;
        decimal flatTotalPayment = requestedAmount + flatTotalInterest;

          flatInstallment = Math.Round(flatInstallment, 2, MidpointRounding.AwayFromZero);


        decimal installmentDifference = Math.Round( Math.Abs(flatInstallment - reducingInstallment),2, MidpointRounding.AwayFromZero);

        Console.WriteLine("Flat Monthly Installment: " + flatInstallment);
        Console.WriteLine("Reducing Monthly Installment: " + reducingInstallment);
        Console.WriteLine("Installment Difference: " + installmentDifference);


        bool approved = true;

        if (age < 21 || age > 60)
     {
         Console.WriteLine("Customer age must be between 21 and 60 years.");
         approved = false;
     }

        if (income < 5000)
    {
         Console.WriteLine("Monthly net income must be at least 5,000.00 EGP.");
         approved = false;
    }

        if (employmentMonths < 6)
    {
         Console.WriteLine("Employment duration must be at least 6 completed months.");
         approved = false;
    }

        if (durationMonths < 6 || durationMonths > 60)
    {
        Console.WriteLine("Financing duration must be between 6 and 60 months.");
        approved = false;
    }

        if (requestedAmount > 500000)
    {
        Console.WriteLine("Requested financing amount must not exceed 500,000.00 EGP.");
        approved = false;
    }

        if (updatedRatio > 40)
    {
        Console.WriteLine("Updated debt-to-income ratio must not exceed 40.00%.");
        approved = false;
    }

    if (remainingIncome < 2000)
    {
        Console.WriteLine("Remaining monthly income must be at least 2,000.00 EGP.");
        approved = false;
    }        


    string riskLevel;

    if (updatedRatio <= 20)
    {
        riskLevel = "Low Risk";
    }
    else if (updatedRatio <= 30)
    {
        riskLevel = "Medium Risk";
    }
    else if (updatedRatio <= 40)
    {
        riskLevel = "High Risk";
    }
    else
    {
        riskLevel = "Unacceptable Risk";
    }


    string decision;

    if (approved)
    {
        decision = "APPROVED";
    }
    else
    {
        decision = "REJECTED";
    }


















        }







    }
}