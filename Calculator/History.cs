using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    internal static class History
    {
        public static List<HistoryItem> Items = [];
        public static void Add(double firstNumber, double secondNumber, string opet, double result)
        {
            Items.Add(new HistoryItem
            {
                Result = result,
                SecondNumber = secondNumber,
                Operator = opet,
                FirstNumber = firstNumber,
            });
        }


        public static string Show()
        {
            string show = "===== History =====";
            foreach (HistoryItem item in Items)
            {
                show += "\n";
                show += item.ToString();

            }

            return show;
        }

        internal static string Clear()
        {
            Items.Clear();
            return "History cleared";
        }
    }




    internal class HistoryItem
    {
        public double FirstNumber { get; set; }
        public double SecondNumber { get; set; }
        public double Result { get; set; }
        public string Operator { get; set; }



        public override string ToString()
        {
            return $"{FirstNumber} {Operator} {SecondNumber} = {Result}";
        }
    }
}
