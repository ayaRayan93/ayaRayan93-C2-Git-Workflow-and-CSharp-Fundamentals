//==========Employee and sales data=============

string EmployeeName = "Mona Adel";
double BaseSalary = -500;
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

    //===========REPORT==========

    Console.WriteLine("Employee Name: " + EmployeeName);
    Console.WriteLine("Net Sales: " + NetSales);
}
else
{
    Console.WriteLine("Error(s):\n" + errorMessage);
}