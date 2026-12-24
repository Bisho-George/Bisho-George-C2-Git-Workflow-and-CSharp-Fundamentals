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

    // ========== REPORT ==========
    Console.WriteLine(employeeName);
    Console.WriteLine(netSales);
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
    //   return rate + penalty(T4)
    //bonus + final compensation(T5)
    //========== REPORT ==========
    //all the Console.WriteLine lines
}
else
{
    // print errorMessage
    Console.WriteLine(errorMessage);
}

