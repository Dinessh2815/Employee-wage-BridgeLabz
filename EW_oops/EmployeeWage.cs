using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW_oops
{
    internal class EmployeeWage
    {
        private const int Wage_Per_Hour = 20;
        private const int Full_Time = 2;
        private const int Part_Time = 1;


        public int ComputingEmpWage()
        {
            int empWage = 0;
            int empHour = 0;
            Random random = new Random();

            int empCheck = random.Next(0, 3);

            switch (empCheck)
            {
                case Full_Time:
                    empHour = 8;
                    break;
                case Part_Time:
                    empHour = 4;
                    break;
                default:
                    empHour = 0;
                    break;
            }
            return empWage = empHour * Wage_Per_Hour;
            
            
        }





    }
}
