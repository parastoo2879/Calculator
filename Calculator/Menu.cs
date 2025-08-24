using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator;

internal class Menu
{
    private (string, string)[] items =
        [
            new ("H","Help"),
            new ("h","History"),
            new("c","Clear History"),
            new ("s","Start"),
            new ("q","Exit"),
        ];




    public override string ToString()
    {
        var menu = "====== MENU =====";
        foreach (var item in items)
        {
            menu += '\n';
            menu += $"{item.Item1} => {item.Item2}";
        }
        menu += '\n';

        menu += "=================";
        return menu;
    }
}
