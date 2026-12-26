//==========Employee and sales data=============

string EmployeeName = "Mona Adel";
double BaseSalary = 8000;
double GrossSales = 210000;
double ReturnProducts = 6000;
double SalesTarget = 120000;
//=============VALIDATION==============
bool isValid = true;
string errorMessage = "";

if(BaseSalary<0)
{
    isValid = false;
    errorMessage += "Base Salary cannot be negative.\n";
}
else if(GrossSales < 0)
{
    isValid = false;
    errorMessage += "Gross Sales cannot be negative.\n";
}
else if (ReturnProducts < 0)
{
    isValid = false;
    errorMessage += "Return Products cannot be negative.\n";
}
else if (ReturnProducts > GrossSales)
{
    isValid = false;
    errorMessage += "Return Products cannot exceed Gross Sales.\n";
}
else if (SalesTarget <= 0)
{
    isValid = false;
    errorMessage += "Sales Target cannot be zero or negative.\n";
}

if (isValid)
{
    //===========CALCULATIONS==========
    double NetSales = GrossSales - ReturnProducts;
    decimal AchievementPercentage = (decimal)(NetSales / SalesTarget) * 100;
    decimal rate = 0;
    if (AchievementPercentage < 50)
    {
        rate = 0; // 5% commission rate
    }
    else if(AchievementPercentage >= 50 && AchievementPercentage < 100)
    {
        rate = 0.02m; // 5% commission rate
    }
    else if(AchievementPercentage >= 100 && AchievementPercentage < 150)
    {
        rate = 0.05m; // 5% commission rate
    }
    else if (AchievementPercentage >= 150)
    {
        rate = 0.08m; // 10% commission rate
    }

    decimal ReturnRate = (decimal)(ReturnProducts / GrossSales) * 100;


    //===========REPORT==========
    Console.WriteLine("============================================================");
    Console.WriteLine("===============MONTHLY SALES COMPENSATION REPORT============");
    Console.WriteLine("============================================================");
    Console.WriteLine("Employee Name             : " + EmployeeName);
    Console.WriteLine("Basic Salary                 : " + BaseSalary);
    Console.WriteLine("------------------------------------------------------------");
    Console.WriteLine("Gross Sales               : " + GrossSales);
    Console.WriteLine("Return Products           : " + ReturnProducts);
    Console.WriteLine("Net Sales                 : " + NetSales);
    Console.WriteLine("Monthly Target            : " + SalesTarget);
    Console.WriteLine("Target Achievement        : " + AchievementPercentage);
    Console.WriteLine("Commission Rate           : " + rate);
    Console.WriteLine("Return Rate               : " + ReturnRate);
    Console.WriteLine("------------------------------------------------------------");
    Console.WriteLine("Commission Rate           : " );
    Console.WriteLine("Original Commission       : " );
    Console.WriteLine("Commission Deduction      : " );
    Console.WriteLine("Final Commission          : ");
    Console.WriteLine("Performance Bonus         : ");
    Console.WriteLine("------------------------------------------------------------");



}
else
{
    Console.WriteLine("Error(s):\n" + errorMessage);
}