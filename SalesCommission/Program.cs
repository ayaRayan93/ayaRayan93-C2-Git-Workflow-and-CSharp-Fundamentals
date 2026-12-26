//==========Employee and sales data=============

string EmployeeName = "Mona Adel";
double BaseSalary = 8000;
double GrossSales = 210000;
double ReturnProducts = 6000;
double SalesTarget = 120000;
//=============VALIDATION==============
bool isValid = true;
string errorMessage = "";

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



    //===========REPORT==========

    Console.WriteLine("Employee Name: " + EmployeeName);
    Console.WriteLine("Net Sales: " + NetSales);
}
else
{

}