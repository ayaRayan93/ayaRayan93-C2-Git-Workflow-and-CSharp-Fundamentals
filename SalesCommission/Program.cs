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

    //===========REPORT==========

    Console.WriteLine("Employee Name: " + EmployeeName);
    Console.WriteLine("Net Sales: " + NetSales);
}
else
{

}