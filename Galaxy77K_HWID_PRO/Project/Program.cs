using System;
using Galaxy77K_HWID_PRO.Resources;

namespace Galaxy77K_HWID_PRO
{
    public class Program
    {
        [STAThread]
        public static void Main()
        {
            Console.WriteLine("=== GALAXY 77K HWID TEST ===");
            Console.WriteLine(Diagnostics.GetFullReport());
            Console.WriteLine();
            Console.WriteLine("Presiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
