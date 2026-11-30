string[] szoveg = File.ReadAllLines("szoveg.txt");

int bekezdesSzam = 0;

int mondatSzam = 0;

int szoSzam = 0;

int maganhangzoSzam = 0;

int massalhangzoSzam = 0;

int menupont;

do
{
    Console.Clear();

    Konzol.Cim("FŐMENÜ");
    Console.WriteLine("[1] A teljes szöveg megjelenítése");
    Console.WriteLine("[2] Statisztika: bekezdések, mondatok, szavak, magánhangzók és mássalhangzók száma");
    Console.WriteLine("[3] Hozzáfűzés a szöveg végére");
    Console.WriteLine("[4] Hozzáfűzés a szöveg elejére");
    Console.WriteLine("[0] Kilépés");
    Console.Write("Választás: ");
    if (!int.TryParse(Console.ReadLine(), out menupont))
    {
        Konzol.Hiba("Hibás menüpont!");

        Console.WriteLine("Nyomj meg egy billentyűt a folytatáshoz...");
        Console.ReadKey(true);

        continue;
    }
    Console.WriteLine();

    switch (menupont)
    {
        case 1:
            //ujrabeolvastatjuk
            szoveg = File.ReadAllLines("szoveg.txt");

            //megjelenites
            foreach (string sor in szoveg)
            {
                Console.WriteLine(sor);
            }

            Console.WriteLine();
            Console.WriteLine("Nyomj meg egy billentyűt a menühöz...");
            Console.ReadKey(true);

            break;

        case 2:
            //ujrabeolvastatjuk
            szoveg = File.ReadAllLines("szoveg.txt");

            //statisztika

            bekezdesSzam = 0; //muszaj lenullazni kulonben mindig ujra hozzaadja
            mondatSzam = 0;
            szoSzam = 0;
            maganhangzoSzam = 0;
            massalhangzoSzam = 0;

            // bekezdések
            foreach (string sor in szoveg)
            {
                if (sor.Length > 0)
                {
                    bekezdesSzam++;
                }
            }

            Console.WriteLine($"A szöveg {bekezdesSzam} bekezdést,");

            // mondatok száma

            foreach (string sor in szoveg)
            {
                mondatSzam += sor.Split(new char[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries).Length;
            }

            Console.WriteLine($"\n{mondatSzam} db mondatot,");

            //szavak

            foreach (string sor in szoveg)
            {
                szoSzam += sor.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).Length;
            }

            Console.WriteLine($"\n{szoSzam} db szavat,");

            //magánhangzok

            foreach (string sor in szoveg)
            {
                foreach (string szo in sor.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries))
                {
                    for (int i = 0; i < szo.Length; i++)
                    {
                        if ("aáeéiíoóöőuúüűAÁEÉIÍOÓÖŐUÚÜŰ".Contains(szo[i]))
                        {
                            maganhangzoSzam++;
                        }
                    }
                }
            }

            Console.WriteLine($"\n{maganhangzoSzam} db magánhangzót,");

            //mássalhangzók

            foreach (string sor in szoveg)
            {
                foreach (string szo in sor.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries))
                {
                    for (int i = 0; i < szo.Length; i++)
                    {
                        if ("bcdfghjklmnpqrstvwxyzBCDFGHJKLMNPQRSTVWXYZ".Contains(szo[i]))
                        {
                            massalhangzoSzam++;
                        }
                    }
                }
            }

            Console.WriteLine($"\nés {massalhangzoSzam} db mássalhagzót tartalmaz tartalmaz.");


            Console.WriteLine();
            Console.WriteLine("Nyomj meg egy billentyűt a menühöz...");
            Console.ReadKey(true);

            break;

        case 3:
            //ujrabeolvastatjuk
            szoveg = File.ReadAllLines("szoveg.txt");

            //hozzafuzes szoveg vegere

            Console.WriteLine("Adj meg egy új bekezdést a szöveg végére! ");
            string ujBekezdes = Console.ReadLine();

            if (ujBekezdes.Length > 0)
            {
                File.AppendAllText("szoveg.txt", ujBekezdes + Environment.NewLine + Environment.NewLine);
                szoveg = File.ReadAllLines("szoveg.txt"); //mentes
            }

            foreach (string sor in szoveg)
            {
                Console.WriteLine(sor);
            }


            Console.WriteLine();
            Console.WriteLine("Nyomj meg egy billentyűt a menühöz...");
            Console.ReadKey(true);

            break;


        case 4:
            //ujrabeolvastatjuk
            szoveg = File.ReadAllLines("szoveg.txt");

            //hozzafuzes a szoveg elejere

            Console.WriteLine("Adj meg egy új bekezdést a szöveg elejére! ");
            string ujBekezdesElore = Console.ReadLine();

            if (ujBekezdesElore.Length > 0)
            {
                string regiSzoveg = File.ReadAllText("szoveg.txt");

                File.WriteAllText("szoveg.txt", ujBekezdesElore + Environment.NewLine + regiSzoveg); //environment lie nmiatt nem csuszik ossze a szoveg
                szoveg = File.ReadAllLines("szoveg.txt"); //mentes
            }

            foreach (string sor in szoveg)
            {
                Console.WriteLine(sor);
            }


            Console.WriteLine();
            Console.WriteLine("Nyomj meg egy billentyűt a menühöz...");
            Console.ReadKey(true);

            break;


        case 0:
            //kilepes

            Console.WriteLine("Viszlát, köszönöm, hogy a programmomat használtad! :)))");

            break;

        default:
            Konzol.Hiba("Hibás menüpont!");

            Console.WriteLine();
            Console.WriteLine("Nyomj meg egy billentyűt a menühöz...");
            Console.ReadKey(true);
            break;
    }
}
while (menupont != 0);