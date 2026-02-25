using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Console.WriteLine("1. feladat");
        Console.Write("Adja meg az aktivitását: ");
        string activity = Console.ReadLine();

        int totalDistance = 0;

        foreach (char c in activity)
        {
            switch (c)
            {
                case 'U':
                    totalDistance += 1;
                    break;
                case 'G':
                    totalDistance += 1;
                    break;
                case 'F':
                    totalDistance += 2;
                    break;
                case 'K':
                    totalDistance += 10;
                    break;
            }
        }

        Console.WriteLine("2. feladat");
        Console.WriteLine($"Az elért távolság: {totalDistance} km.");
    }
}