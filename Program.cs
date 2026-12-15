using System;

class Program
{
    static void Main()
    {
        Random rnd = new Random();

        int oszlop = 0;
        while (oszlop < 5 || oszlop > 70)
        {
            Console.Write("Add meg az oszlopok szamat (5-70): ");
            oszlop = int.Parse(Console.ReadLine());
        }

        int sor = 0;
        while (sor < 5 || sor > 20)
        {
            Console.Write("Add meg a sorok szamat (5-20): ");
            sor = int.Parse(Console.ReadLine());
        }

        int maxAkna = (sor * oszlop) / 10;
        if (maxAkna < 1) maxAkna = 1;

        int aknaDb = 0;
        while (aknaDb < 1 || aknaDb > maxAkna)
        {
            Console.Write("Aknak szama (1-" + maxAkna + "): ");
            aknaDb = int.Parse(Console.ReadLine());
        }

        // 0: ures, 1: akna, 2: kilott akna, 3: melle
        int[,] palya = new int[sor, oszlop];

        int db = 0;
        while (db < aknaDb)
        {
            int rs = rnd.Next(sor);
            int ro = rnd.Next(oszlop);
            if (palya[rs, ro] == 0)
            {
                palya[rs, ro] = 1;
                db++;
            }
        }
    }
}