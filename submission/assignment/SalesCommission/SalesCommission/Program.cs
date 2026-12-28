// ========== EMPLOYEE DATA ==========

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
else if (monthlyTarget <= 0)
{
    isValid = false;
    errorMessage = "Monthly target cannot be negative.";
}
if (returnedValue > grossSales)
{
    isValid = false;
    errorMessage = "Returned value cannot be greater than gross sales.";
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
    Console.WriteLine($"{"Employee Name", -21}:{employeeName}");
    Console.WriteLine($"{"Basic Salary", -21}:{basicSalary:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"{"Gross Sales", -21}:{grossSales:N2} EGP");
    Console.WriteLine($"{"Returned Value", -21}:{returnedValue:N2} EGP");
    Console.WriteLine($"{"Net Sales", -21}:{netSales:N2} EGP");
    Console.WriteLine($"{"Monthly Target", -21}:{monthlyTarget:N2} EGP");
    Console.WriteLine($"{"Target Achievement", -21}:{targetAchievement:F2}%");
    Console.WriteLine($"{"Return Rate", -21}:{returnRate:F2}%");
    Console.WriteLine($"{"Commission Rate", -21}:{commissionRate:P2}");
    Console.WriteLine($"{"Original Commission", -21}:{commission:N2} EGP");
    Console.WriteLine($"{"Commission Deduction", -21}:{commissionDeduction:N2} EGP");
    Console.WriteLine($"{"Final Commission", -21}:{finalCommission:N2} EGP");
    Console.WriteLine($"{"Bonus", -21}:{bonus:N2} EGP");
    Console.WriteLine($"{"Total Compensation", -21}:{compensation:N2} EGP");
    Console.WriteLine($"{"Performance Status", -21}: {performanceStatus}");
}
else
{
    // print errorMessage
    Console.WriteLine(errorMessage);
}

