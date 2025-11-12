using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW_oops
{
    internal class EmployeeWage
    {
        private int Wage_Per_Hour;
        private int maxWorkingDay;
        private int maxWorkingHours;
        private string CompanyName;

        public EmployeeWage(string CompanyName, int Wage_Per_Hour, int maxWorkingDay, int maxWorkingHour)
        {
            this.CompanyName = CompanyName;
            this.Wage_Per_Hour = Wage_Per_Hour;
            this.maxWorkingHours = maxWorkingHour;
            this.maxWorkingDay = maxWorkingDay;
        }


        public void ComputeEmpWage()
        {
            int totalEmpHours = 0;
            int totalWorkingDays = 0;
            int empWage = 0;
            int empHour = 0;
            while (totalEmpHours <= maxWorkingHours && totalWorkingDays < maxWorkingDay)
            {
                totalWorkingDays++;

                Random random = new Random();

                int empCheck = random.Next(0, 3);

                switch (empCheck)
                {
                    case 2:
                        empHour = 8;
                        break;
                    case 1:
                        empHour = 4;
                        break;
                    default:
                        empHour = 0;
                        break;
                }
                totalEmpHours += empHour;

                Console.WriteLine("Day:" + totalWorkingDays + " Emp Hour:" + empHour);

            }
            empWage = totalEmpHours * Wage_Per_Hour;
            Console.WriteLine(empWage);


        }





    }
}
