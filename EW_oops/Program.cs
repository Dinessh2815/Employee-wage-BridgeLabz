namespace EW_oops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int EMP_FULL_TIME = 1;
            Random random = new Random();
            int empcheck = random.Next(0, 2);

            if(empcheck == EMP_FULL_TIME)
            {
                Console.WriteLine("Employee is present");
            }
            else
            {
                Console.WriteLine("Employee is absent");
            }

        }
    }
}
