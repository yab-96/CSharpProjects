using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    internal class Program
    {
        static void DivisionByZero(int x, int y)
        {
            if (y == 0)
            {
                throw new DivideByZeroException("not possible to divide by zero");
                //return x/y;
                
            }
           // Console.WriteLine(x / y);
        }
        static void Main(string[] args)
        {
            try
            {
                DivisionByZero(9, 0);
            }
            catch (DivideByZeroException exdiv)
            {
                Console.WriteLine(exdiv.Message);
            }
        }
    }
}
