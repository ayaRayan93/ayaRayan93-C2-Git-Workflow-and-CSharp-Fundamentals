//==========Employee and sales data=============

string employeeName = "Mona Adel";
decimal baseSalary = 8000;
decimal grossSales = 210000;
decimal returnProducts = 6000;
decimal salesTarget = 120000;
//=============VALIDATION==============
bool isValid = true;
string errorMessage = "";

if(baseSalary<0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.\n";
}
else if(grossSales < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.\n";
}
else if (returnProducts < 0)
{
    isValid = false;
    errorMessage = "Error: Return Products cannot be negative.\n";
}
else if (returnProducts > grossSales)
{
    isValid = false;
    errorMessage = "Error: Return Products cannot exceed Gross Sales.\n";
}
else if (salesTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.\n";
}

if (isValid)
{
    //===========CALCULATIONS==========
    decimal NetSales = grossSales - returnProducts;
    decimal AchievementPercentage = NetSales / salesTarget * 100;
    int rate = 0;
    string PerformanceStatus = "";
    if (AchievementPercentage < 50)
    {
        rate = 0;
        PerformanceStatus = "Needs Improvement";
    }
    else if(AchievementPercentage >= 50 && AchievementPercentage < 100)
    {
        rate = 2;
        PerformanceStatus = "Below Target";
    }
    else if(AchievementPercentage >= 100 && AchievementPercentage < 150)
    {
        rate = 5; 
        PerformanceStatus = "Target Achieved";
    }
    else if (AchievementPercentage >= 150)
    {
        rate = 8; 
        PerformanceStatus = "Outstanding";
    }

    decimal ReturnRate = 0;
    if(grossSales > 0)
    {
        ReturnRate=returnProducts / grossSales * 100;
    }
    int Bonus = 0;
    if (ReturnRate <= 5 && AchievementPercentage >= 150)
    {
        Bonus = 2000;
    }
   
    decimal OriginalCommission = NetSales * rate;
    decimal CommissionDeduction = 0;
    if (ReturnRate > 10)
    {
       CommissionDeduction = OriginalCommission * (50 / 100);
    }
    else if (ReturnRate== 10)
    {
        CommissionDeduction = 0;
    }
    else
    {
       CommissionDeduction = OriginalCommission * (ReturnRate / 100);
    }

    decimal FinalCommission = OriginalCommission - CommissionDeduction;
    decimal FinalCompensation = baseSalary + FinalCommission + Bonus;

   

    //===========REPORT==========
    Console.WriteLine(" ============================================================");
    Console.WriteLine(" ===============MONTHLY SALES COMPENSATION REPORT============");
    Console.WriteLine(" ============================================================");
    Console.WriteLine(" Employee Name             : " + employeeName);
    Console.WriteLine(" Basic Salary              : " + baseSalary.ToString("N2")+"EGP");
    Console.WriteLine(" ------------------------------------------------------------");
    Console.WriteLine(" Gross Sales               : " + grossSales.ToString("N2")+" EGP");
    Console.WriteLine(" Return Products           : " + returnProducts.ToString("N2")+" EGP");
    Console.WriteLine(" Net Sales                 : " + NetSales.ToString("N2")+" EGP");
    Console.WriteLine(" Monthly Target            : " + salesTarget.ToString("N2")+" EGP");
    Console.WriteLine(" Target Achievement        : " + AchievementPercentage.ToString("N2")+"%");
    Console.WriteLine(" Return Rate               : " + ReturnRate.ToString("N2")+"%");
    Console.WriteLine(" ------------------------------------------------------------");
    Console.WriteLine(" Commission Rate           : " + rate+"%");
    Console.WriteLine(" Original Commission       : " + OriginalCommission.ToString("N2")+" EGP");
    Console.WriteLine(" Commission Deduction      : " + CommissionDeduction.ToString("N2")+" EGP");
    Console.WriteLine(" Final Commission          : " + FinalCommission.ToString("N2")+" EGP");
    Console.WriteLine(" Performance Bonus         : " + Bonus.ToString("N2")+" EGP");
    Console.WriteLine(" ------------------------------------------------------------");
    Console.WriteLine(" Final Compensation        : " + FinalCompensation.ToString("N2")+" EGP");
    Console.WriteLine(" Performance Status        : " + PerformanceStatus);




}
else
{
    Console.WriteLine("Error(s):\n" + errorMessage);
}