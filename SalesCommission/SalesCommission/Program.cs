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

