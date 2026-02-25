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
        string aktivitás = Console.ReadLine();

        int megtettTavolsag = 0;

        bool voltUszas = false;
        bool voltGyaloglas = false;
        bool voltFutas = false;
        bool voltKerekparozas = false;

        foreach (char betu in aktivitás)
        {
            switch (betu)
            {
                case 'U':
                    megtettTavolsag += 1;
                    voltUszas = true;
                    break;
                case 'G':
                    megtettTavolsag += 1;
                    voltGyaloglas = true;
                    break;
                case 'F':
                    megtettTavolsag += 2;
                    voltFutas = true;
                    break;
                case 'K':
                    megtettTavolsag += 10;
                    voltKerekparozas = true;
                    break;
            }
        }

        Console.WriteLine("2. feladat");
        Console.WriteLine($"Az elért távolság: {megtettTavolsag} km.");

        Console.WriteLine("3. feladat");

        int jutalom = 0;

        if (voltUszas && voltGyaloglas && voltFutas && voltKerekparozas)
        {
            jutalom = 10;
            Console.WriteLine("Bravó! Jutalma még 10 km.");
        }
        else
        {
            Console.WriteLine("Nem jár jutalom.");
        }

        Console.WriteLine("4. feladat");

        int vegsoEredmeny = megtettTavolsag + jutalom;

        if (vegsoEredmeny >= 40)
        {
            Console.WriteLine($"Eredménye: {vegsoEredmeny} km. Gratulálok, kihívás teljesítve!");
        }
        else
        {
            Console.WriteLine($"Eredménye: {vegsoEredmeny} km. Legközelebb sikerül!");
        }
    }
}