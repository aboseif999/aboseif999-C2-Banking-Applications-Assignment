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

    flatTotalInterest = Math.Round(flatTotalInterest, 2, MidpointRounding.AwayFromZero);

        decimal flatInstallment = (requestedAmount + flatTotalInterest) / durationMonths;

    flatInstallment = Math.Round(flatInstallment, 2, MidpointRounding.AwayFromZero);

        decimal flatTotalPayment = requestedAmount + flatTotalInterest;

    flatTotalPayment = Math.Round(flatTotalPayment, 2, MidpointRounding.AwayFromZero);

        decimal installmentDifference = Math.Round( Math.Abs(flatInstallment - reducingInstallment),2, MidpointRounding.AwayFromZero);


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

    // 2.6 final financing report
        Console.WriteLine("\n==============================================================================================");
        Console.WriteLine("SMART LOAN MANAGEMENT SYSTEM - FINANCING REPORT");
        Console.WriteLine("==============================================================================================");
        Console.WriteLine("Customer Reference             : " + reference);
        Console.WriteLine("Application Date               : " + applicationDate.ToString("dd/MM/yyyy"));
        Console.WriteLine("----------------------------------------------------------------------------------------------");
        Console.WriteLine("CUSTOMER PROFILE");
        Console.WriteLine("Full Name                      : " + formattedName);
        Console.WriteLine("National ID                    : " + cleanNationalId);
        Console.WriteLine("Email                          : " + cleanEmail);
        Console.WriteLine("Email Provider                 : " + provider);
        Console.WriteLine("Date of Birth                  : " + dateOfBirth.ToString("dd/MM/yyyy"));
        Console.WriteLine("Age                            : " + age + " years");
        Console.WriteLine("Employment Start Date          : " + employmentStart.ToString("dd/MM/yyyy"));
        Console.WriteLine("Employment Duration            : " + employmentMonths + " months");
        Console.WriteLine("----------------------------------------------------------------------------------------------");
        Console.WriteLine("REQUESTED FINANCING");
        Console.WriteLine("Financing Amount               : " + requestedAmount.ToString("N2") + " EGP");
        Console.WriteLine("Financing Duration             : " + durationMonths + " months");
        Console.WriteLine("Annual Interest Rate           : " + annualRate.ToString("F2") + "%");
        Console.WriteLine("----------------------------------------------------------------------------------------------");
        Console.WriteLine("FINANCIAL POSITION");
        Console.WriteLine("Monthly Net Income             : " + income.ToString("N2") + " EGP");
        Console.WriteLine("Monthly Living Expenses        : " + expenses.ToString("N2") + " EGP");
        Console.WriteLine("Existing Monthly Debt Payments : " + existingDebt.ToString("N2") + " EGP");
        Console.WriteLine("Disposable Income Before Fin.  : " + disposableBefore.ToString("N2") + " EGP");
        Console.WriteLine("Current Debt-to-Income Ratio   : " + currentRatio.ToString("F2") + "%");
        Console.WriteLine("Total Monthly Debt After Fin.  : " + totalDebtAfter.ToString("N2") + " EGP");
        Console.WriteLine("Updated Debt-to-Income Ratio   : " + updatedRatio.ToString("F2") + "%");
        Console.WriteLine("Remaining Monthly Income       : " + remainingIncome.ToString("N2") + " EGP");
        Console.WriteLine("----------------------------------------------------------------------------------------------");
        Console.WriteLine("RISK AND ELIGIBILITY");
        Console.WriteLine("Risk Classification            : " + riskLevel);
        Console.WriteLine("Application Decision           : " + decision);

        
if (decision == "APPROVED")
{
    Console.WriteLine("First Payment Date             : " + applicationDate.AddMonths(1).ToString("dd/MM/yyyy"));
    Console.WriteLine("Final Payment Date             : " + applicationDate.AddMonths(durationMonths).ToString("dd/MM/yyyy"));
}
  
        decimal openingBalance = requestedAmount;
        decimal reducingTotalInterest = 0;

      if (decision == "APPROVED")
   {
    Console.WriteLine("\n===== REPAYMENT SCHEDULE =====");
    Console.WriteLine("Month\tDue Date\tOpening Balance\tPayment\tInterest\tPrincipal\tClosing Balance");
   }

    for (int month = 1; month <= durationMonths; month++)
{
    decimal interest = Math.Round(openingBalance * monthlyRate, 2, MidpointRounding.AwayFromZero);

    reducingTotalInterest += interest;

    decimal payment = reducingInstallment;
    decimal principal = payment - interest;

    if (month == durationMonths)
    {
        payment = openingBalance + interest;
        payment = Math.Round(payment, 2, MidpointRounding.AwayFromZero);
        principal = openingBalance;
    }

    decimal closingBalance = openingBalance - principal;

    closingBalance = Math.Round( closingBalance, 2, MidpointRounding.AwayFromZero);

    DateTime currentDueDate = applicationDate.AddMonths(month);

    if (decision == "APPROVED")
    {
        Console.WriteLine(
            month + "\t" +
            currentDueDate.ToString("dd/MM/yyyy") + "\t" +
            openingBalance.ToString("F2") + "\t\t" +
            payment.ToString("F2") + "\t" +
            interest.ToString("F2") + "\t" +
            principal.ToString("F2") + "\t" +
            closingBalance.ToString("F2"));
    }

    openingBalance = closingBalance;
}
decimal reducingTotalPayment = requestedAmount + reducingTotalInterest;

reducingTotalPayment = Math.Round(reducingTotalPayment, 2, MidpointRounding.AwayFromZero);
decimal interestDifference = Math.Round(Math.Abs(flatTotalInterest - reducingTotalInterest),2, MidpointRounding.AwayFromZero);

decimal paymentDifference = Math.Round(Math.Abs(flatTotalPayment - reducingTotalPayment),2, MidpointRounding.AwayFromZero);

string cheaperPlan;

if (flatTotalPayment < reducingTotalPayment)
{
    cheaperPlan = "Flat Interest Plan";
}
else if (reducingTotalPayment < flatTotalPayment)
{
    cheaperPlan = "Reducing Balance Plan";
}
else
{
    cheaperPlan = "Both plans cost the same";
}

Console.WriteLine("\n===== LOAN PLANS COMPARISON =====");

Console.WriteLine("Flat Monthly Installment: " + flatInstallment.ToString("F2"));
Console.WriteLine("Reducing Monthly Installment: " + reducingInstallment.ToString("F2"));
Console.WriteLine("Installment Difference: " + installmentDifference.ToString("F2"));

Console.WriteLine("Flat Total Interest: " + flatTotalInterest.ToString("F2"));
Console.WriteLine("Reducing Total Interest: " + reducingTotalInterest.ToString("F2"));
Console.WriteLine("Interest Difference: " + interestDifference.ToString("F2"));

Console.WriteLine("Flat Total Payment: " + flatTotalPayment.ToString("F2"));
Console.WriteLine("Reducing Total Payment: " + reducingTotalPayment.ToString("F2"));
Console.WriteLine("Payment Difference: " + paymentDifference.ToString("F2"));

Console.WriteLine("Cheaper Plan: " + cheaperPlan);












        }







    }
}