using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    internal class Help
    {
        private (string, string)[] items =
    [
            new ("+","Add"),
            new ("-","Minus"),
            new ("*","Multiple"),
            new ("/","Divide")
    ];



        public override string ToString()
        {
            var help = "====== Help =====";
            foreach (var item in items)
            {
                help += '\n';
                help += $"{item.Item1} => {item.Item2}";
            }
            help += '\n';

            help += "=================";
            return help;
        }
    }
}
