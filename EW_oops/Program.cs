namespace EW_oops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EmployeeWage emp1 = new EmployeeWage();
            const int WorkingDays = 20;

            int totalEmpWage = 0;
            for (int days = 1; days <= WorkingDays; days++)
            {
                totalEmpWage += emp1.ComputingEmpWage();
                Console.WriteLine($"day {days} earning is {totalEmpWage}");

            }

            Console.WriteLine(totalEmpWage);

        }
    }
}
