using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pierwszy_c_
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.Write("Podaj wage: ");
            string stringwaga = Console.ReadLine();
            double waga = double.Parse(stringwaga);

            Console.Write("Podaj wzrost: ");
            string stringwzrost = Console.ReadLine();
            double wzrost = double.Parse(stringwzrost);

            double BMI = waga / (wzrost * wzrost);
            if (BMI < 18.5)
            {
                Console.WriteLine("Niedowaga");
            }
            else if (BMI > 18.5 && BMI < 24.9) {
                Console.WriteLine("Waga prawidłowa");
            }
            else if(BMI > 24.9 && BMI < 29.9){
                Console.WriteLine("Nadwaga");
            }
            else if (BMI > 29.9 && BMI < 34.9) {
                Console.WriteLine("Otyłość");
            }
            else
            {
                Console.WriteLine("Otyłość olbrzymia");
            }
            

        }
    }
}
