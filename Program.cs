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


        int maradt = aknaDb;
        int lovesSzam = 0;
        int talalt = 0;

        Console.Clear();
        Console.WriteLine("AKNA SEMLEGESITES");
        Console.WriteLine("Lovesek: 0 | Megmaradt aknak: " + maradt + " | Hatekonysag: 0%");
        Console.WriteLine();

        while (maradt > 0)
        {
            int x = 0;
            int y = 0;

            while (true)
            {
                Console.Write("Loves oszlopa: ");
                string be1 = Console.ReadLine().ToLower();

                if (be1 == "exit")
                {
                    Console.WriteLine("Kilepett a jatekbol.");
                    return;
                }

                if (be1 == "map")
                {
                    Console.Write("  ");
                    for (int j = 1; j <= oszlop; j++)
                    {
                        Console.Write(j + " ");
                    }
                    Console.WriteLine();

                    for (int i = 0; i < sor; i++)
                    {
                        Console.Write((i + 1) + " ");
                        for (int j = 0; j < oszlop; j++)
                        {
                            if (palya[i, j] == 2) Console.Write("X ");
                            else if (palya[i, j] == 3) Console.Write("o ");
                            else Console.Write(". ");
                        }
                        Console.WriteLine();
                    }
                    Console.WriteLine(". erintetlen   o melleloves   X talalat");
                    continue;
                }

                Console.Write("Loves sora: ");
                string be2 = Console.ReadLine().ToLower();

                if (be2 == "exit")
                {
                    Console.WriteLine("Kilepett a jatekbol.");
                    return;
                }

                if (be2 == "map")
                {
                    Console.Write("  ");
                    for (int j = 1; j <= oszlop; j++)
                    {
                        Console.Write(j + " ");
                    }
                    Console.WriteLine();

                    for (int i = 0; i < sor; i++)
                    {
                        Console.Write((i + 1) + " ");
                        for (int j = 0; j < oszlop; j++)
                        {
                            if (palya[i, j] == 2) Console.Write("X ");
                            else if (palya[i, j] == 3) Console.Write("o ");
                            else Console.Write(". ");
                        }
                        Console.WriteLine();
                    }
                    Console.WriteLine(". erintetlen   o melleloves   X talalat");
                    continue;
                }

                int o = int.Parse(be1);
                int s = int.Parse(be2);

                if (o >= 1 && o <= oszlop && s >= 1 && s <= sor)
                {
                    x = o - 1;
                    y = s - 1;
                    break;
                }
                else
                {
                    Console.WriteLine("Nem jo koordinata, probald ujra!");
                }
            }

            lovesSzam++;
            Console.Clear();

            if (palya[y, x] == 1)
            {
                palya[y, x] = 2;
                talalt++;
                maradt--;

                double hat = 100.0 * talalt / lovesSzam;
                Console.WriteLine("AKNA SEMLEGESITES");
                Console.WriteLine($"Lovesek: {lovesSzam} | Megmaradt aknak: {maradt} | Hatekonysag: {hat:0.##}%");
                Console.WriteLine();
                Console.WriteLine("Talalat! Az akna semlegesitve.");
            }
            else if (palya[y, x] == 2)
            {
                double hat = 100.0 * talalt / lovesSzam;
                Console.WriteLine("AKNA SEMLEGESITES");
                Console.WriteLine($"Lovesek: {lovesSzam} | Megmaradt aknak: {maradt} | Hatekonysag: {hat:0.##}%");
                Console.WriteLine();
                Console.WriteLine("Ezt az aknat mar eltalalta!");
                Console.WriteLine("Ezt az aknat mar eltalalta!");
            }
            else
            {
                if (palya[y, x] == 0)
                {
                    palya[y, x] = 3;
                }
                double hat = 100.0 * talalt / lovesSzam;
                Console.WriteLine("AKNA SEMLEGESITES");
                Console.WriteLine($"Lovesek: {lovesSzam} | Megmaradt aknak: {maradt} | Hatekonysag: {hat:0.##}%");
                Console.WriteLine();
                Console.WriteLine("Ures mezo.");

                bool vanSzomszed = false;

                if (y - 1 >= 0 && palya[y - 1, x] == 1)
                {
                    Console.WriteLine("Akna eszakra.");
                    vanSzomszed = true;
                }
                if (y - 1 >= 0 && x + 1 < oszlop && palya[y - 1, x + 1] == 1)
                {
                    Console.WriteLine("Akna eszakkeletre.");
                    vanSzomszed = true;
                }
                if (x + 1 < oszlop && palya[y, x + 1] == 1)
                {
                    Console.WriteLine("Akna keletre.");
                    vanSzomszed = true;
                }
                if (y + 1 < sor && x + 1 < oszlop && palya[y + 1, x + 1] == 1)
                {
                    Console.WriteLine("Akna delkeletre.");
                    vanSzomszed = true;
                }
                if (y + 1 < sor && palya[y + 1, x] == 1)
                {
                    Console.WriteLine("Akna delre.");
                    vanSzomszed = true;
                }
                if (y + 1 < sor && x - 1 >= 0 && palya[y + 1, x - 1] == 1)
                {
                    Console.WriteLine("Akna delnyugatra.");
                    vanSzomszed = true;
                }
                if (x - 1 >= 0 && palya[y, x - 1] == 1)
                {
                    Console.WriteLine("Akna nyugatra.");
                    vanSzomszed = true;
                }
                if (y - 1 >= 0 && x - 1 >= 0 && palya[y - 1, x - 1] == 1)
                {
                    Console.WriteLine("Akna eszaknyugatra.");
                    vanSzomszed = true;
                }

                if (!vanSzomszed)
                {
                    Console.WriteLine("A vizsgalt mezokon nincs akna.");
                }
            }
        }

        Console.WriteLine("Gyozelem! Minden akna semlegesitve lett.");





    }
}
