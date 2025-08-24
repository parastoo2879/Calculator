using System.ComponentModel.Design;

namespace Calculator;

internal class Program
{
    static void Main(string[] args)
    {
        Message.Info("Hi , Welcome to the Calculator App .");
        var menu = new Menu();
        Message.Info(menu);
        while (true)
        {
            Message.Primary("=> ");
            var input = Console.ReadLine();

            switch (input)
            {
                case "s":
                    {
                        var calc = new Calculator();
                        calc.Start();
                    }
                    break;
                case "H":
                    {
                        var help = new Help();
                        Message.Info(help.ToString());
                    }
                    break;
                case "q": return;

                case "h":
                    {

                        Message.Warning(History.Show());
                    }
                    break;
                case "c":
                    {

                        Message.Warning(History.Clear());
                    }
                    break;
                default: Message.Info(menu); break;
            }
        }
    }
}
