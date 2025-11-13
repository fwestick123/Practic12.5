using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp17
{
    internal class Settings
    {
        private static readonly string path = "*/Config.json";

        internal static void ShowInfo()
        {
            Console.WriteLine(path);
        }
    }
}
