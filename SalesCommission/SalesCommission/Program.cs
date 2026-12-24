// ========== EMPLOYEE DATA ==========
using System.Net.NetworkInformation;

string employeeName = "Mona Adel";
decimal basicSalary, grossSales, returnedValue, monthlyTarget;
 basicSalary = 8000m;
 grossSales = 210000m;
 returnedValue = 6000m;
 monthlyTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";
if (basicSalary < 0) 
{
    isValid = false;
    errorMessage = "Basic salary cannot be negative.";
} else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Gross sales cannot be negative.";
}
else if (returnedValue < 0)
{
    isValid = false;
    errorMessage = "Returned value cannot be negative.";
}
else if (monthlyTarget < 0)
{
    isValid = false;
    errorMessage = "Monthly target cannot be negative.";
}


// the checks (Task 2)
if (isValid)
{
    //========== CALCULATIONS ==========
    decimal netSales = grossSales - returnedValue;

    // ========== COMMISSION RATE ==========
    decimal targetAchievement = netSales / monthlyTarget * 100;
    decimal commissionRate = 0m;
    if (targetAchievement < 50)
    {

        commissionRate = 0m;
    }
    else if (targetAchievement >= 50 && targetAchievement < 100)
    {
        commissionRate = .02m;
    }
    else if (targetAchievement >= 100 && targetAchievement < 150)
    {
        commissionRate = 0.05m;
    }
    else if (targetAchievement >= 150)
    {
        commissionRate = 0.08m;
    }
    decimal commission = netSales * commissionRate;
    // ========== RETURN RATE PENALTY ==========
    decimal returnRate = 0m;
    if (grossSales > 0)
    {
        returnRate = returnedValue / grossSales * 100;
    }
    decimal commissionDeduction = 0m;
    if (returnRate > 10)
    {
        commissionDeduction = commission * .5m;
    }
    decimal finalCommission = commission - commissionDeduction;
    // ========== BONUS ==========
    decimal bonus = 0m;
    if (targetAchievement >= 150 && returnRate <= 5)
    {
        bonus = 2000m;
    } else
    {
        bonus = 0m;
    }
    // ========== COMPENSATION ==========
    decimal compensation = basicSalary + finalCommission + bonus;
    // ========== PERFORMANCE STATUS ==========
    string performanceStatus;

    if (targetAchievement >= 150)
    {
        performanceStatus = "Outstanding";
    }
    else if (targetAchievement >= 100)
    {
        performanceStatus = "Target Achieved";
    }
    else if (targetAchievement >= 50)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }
    // ========== REPORT ==========
    Console.WriteLine("==================================================\n\tMONTHLY SALES COMPENSATION REPORT\n==================================================");
    Console.WriteLine($"Employee Name\t\t:{employeeName}");
    Console.WriteLine($"Basic Salary\t\t:{basicSalary:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Gross Sales\t\t:{grossSales:N2} EGP");
    Console.WriteLine($"Returned Value\t\t:{returnedValue:N2} EGP");
    Console.WriteLine($"Net Sales\t\t:{netSales:N2} EGP");
    Console.WriteLine($"Monthly Target\t\t:{monthlyTarget:N2} EGP");
    Console.WriteLine($"Target Achievement\t\t:{targetAchievement:F2}%");
    Console.WriteLine($"Return Rate\t\t:{returnRate:F2}%");
    Console.WriteLine($"Commission Rate\t\t:{commissionRate:P2}");
    Console.WriteLine($"Original Commission\t\t:{commission:N2} EGP");
    Console.WriteLine($"Commission Deduction\t\t:{commissionDeduction:N2} EGP");
    Console.WriteLine($"Final Deduction\t\t:{finalCommission:N2} EGP");
    Console.WriteLine($"Bonus\t\t:{bonus:N2} EGP");
    Console.WriteLine($"Total Compensation\t\t:{compensation:N2} EGP");
    Console.WriteLine($"Performance Status\t\t: {performanceStatus}");
}
else
{
    // print errorMessage
    Console.WriteLine(errorMessage);
}

