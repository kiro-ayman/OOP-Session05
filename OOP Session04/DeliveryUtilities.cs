using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session04
{
    internal static class DeliveryUtilities
    {
        public static void PrintSeparator()
        {
            Console.WriteLine("================================");
        }
        public static void PrintSystemTitle()
        {
            PrintSeparator();
            Console.WriteLine("delivery center");
            PrintSeparator();   
        }
    }
}
