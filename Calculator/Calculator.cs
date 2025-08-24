using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    internal class Calculator
    {

        public void Start()
        {
            Functions func = new Functions();
            double? result = null;
            while (true)
            {
                try
                {
                    if (result != null)
                        Message.Primary($"First number or 'q' to exit or use ({result}) => ");
                    else
                        Message.Primary($"First number or 'q' to exit => ");

                    var input1 = Message.ReadFilteredLine("q0123456789");

                    if (input1 == "q") break;

                    var num1 = Convert.ToDouble(string.IsNullOrEmpty(input1) && result != null ? result! : Convert.ToDouble(input1));

                    Message.Primary("Operator '+ - * / ' => ");
                    var op =Message.ReadFilteredLine("q+-*/");
                    if (op == "q") break;
                    Message.Primary("Seccond number => ");
                    var input2 = Message.ReadFilteredLine("q0123456789");
                    if (input2 == "q") break;
                    var num2 = Convert.ToDouble(input2);

                    result = op switch
                    {
                        "+" => func.Add(num1, num2),
                        "-" => func.Minus(num1, num2),
                        "*" => func.Multiple(num1, num2),
                        "/" => func.Divide(num1, num2),
                        _ => throw new InvalidOperationException("Invalid operator")
                    };

                    Message.Success($"Result : {result}");
                    History.Add(num1, num2, op, (double)result);
                }
                catch (Exception ex) { Message.Error(ex.Message); }

            }
        }

      
    }
}
