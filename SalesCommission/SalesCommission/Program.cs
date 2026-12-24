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

