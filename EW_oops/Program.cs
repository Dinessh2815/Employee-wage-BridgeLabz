namespace EW_oops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EmployeeWage tcs = new EmployeeWage("TCS", 20, 20, 100);
            EmployeeWage infosys = new EmployeeWage("Infosys", 25, 22, 90);
            EmployeeWage wipro = new EmployeeWage("Wipro", 30, 18, 110);

            tcs.ComputeEmpWage();
            infosys.ComputeEmpWage();
            wipro.ComputeEmpWage();

        }
    }
}
