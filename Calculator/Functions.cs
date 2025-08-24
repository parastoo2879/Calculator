using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    internal class Functions
    {
        public double Add(double a , double b)=> a+ b;
        public double Minus (double a , double b)=> a-b;
        public double Multiple (double a , double b) => a * b;
        public double Divide(double a, double b) => b==0 ? throw new InvalidOperationException("Divided by zero"): a / b;
    }



  
}
