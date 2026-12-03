string[] szoveg = File.ReadAllLines("szoveg.txt");

//----------------------------------------------VÁLTOZÓK-------------------------------------------------------
int bekezdesSzam = 0;

int mondatSzam = 0;

int szoSzam = 0;

int maganhangzoSzam = 0;

int massalhangzoSzam = 0;

int menupont;

List<char> betukLista = new List<char>();
//--------------------------------------------------------------------------------------------------------------

//----------------------------------------------METÓDUSOK-------------------------------------------------------

//menu

void Menu()
{
    Konzol.Cim("FŐMENÜ");
    Console.WriteLine("[1] A teljes szöveg megjelenítése");
    Console.WriteLine("[2] Statisztika: bekezdések, mondatok, szavak, magánhangzók és mássalhangzók száma");
    Console.WriteLine("[3] Hozzáfűzés a szöveg végére");
    Console.WriteLine("[4] Hozzáfűzés a szöveg elejére");
    Console.WriteLine("[0] Kilépés");
    Console.Write("Választás: ");
}

void ReadAllLines()
{
    szoveg = File.ReadAllLines("szoveg.txt");
}

//szoveg kiiras metodus
void TeljesSzovegKiiras()
{
    foreach (string sor in szoveg)
    {
        Console.WriteLine(sor);
    }
}

//szoveg ujrairasa
void SzovegUjraIras()
{
    szoveg = File.ReadAllLines("szoveg.txt");
}

//betuket listaba
void BetukList()
{
    betukLista.Clear();

    foreach (string sor in szoveg)
    {
        foreach (string szo in sor.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries))
        {
            for (int i = 0; i < szo.Length; i++)
            {
                betukLista.Add(szo[i]);
            }
        }
    }
}



//termaltisztito
void Torol()
{
    Console.Clear();
    Console.Write("\x1b[3J"); //töröljük a scrollbacket is
}


//tovabb billenytu
void NyomjBill()
{
    Console.WriteLine();
    Console.WriteLine("Nyomj meg egy billentyűt a menühöz...");
    Console.ReadKey(true);
}

//--------------------------------------------------------------------------------------------------------------


do
{
    Torol();

    Menu();

    if (!int.TryParse(Console.ReadLine(), out menupont))
    {
        menupont = -1;  // érvénytelen érték, így a default ág fut le, és nem lép ki
    }
    Console.WriteLine();

    switch (menupont)
    {
        case 1:
            //ujrabeolvastatjuk
            ReadAllLines();

            Torol();

            TeljesSzovegKiiras();

            NyomjBill();

            break;

        case 2:
            //ujrabeolvastatjuk
            ReadAllLines();

            //--------------------------------statisztika------------------------------------

            bekezdesSzam = 0; //muszaj lenullazni kulonben mindig ujra hozzaadja
            mondatSzam = 0;
            szoSzam = 0;
            maganhangzoSzam = 0;
            massalhangzoSzam = 0;

            // bekezdések

            // mondatok száma

            //szavak
            foreach (string sor in szoveg)
            {
                if (!string.IsNullOrWhiteSpace(sor))
                {
                    bekezdesSzam++;
                }

                mondatSzam += sor.Split(new char[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries).Count(m => !string.IsNullOrWhiteSpace(m));

                szoSzam += sor.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).Length;
            }

            //magánhangzok és mássalhangzók

            BetukList();

            foreach (char betu in betukLista)
            {
                if ("aáeéiíoóöőuúüűAÁEÉIÍOÓÖŐUÚÜŰ".Contains(betu))
                {
                    maganhangzoSzam++;
                }

                if ("bcdfghjklmnpqrstvwxyzBCDFGHJKLMNPQRSTVWXYZ".Contains(betu))
                {
                    massalhangzoSzam++;
                }
            }

            //----------KIIRAS---------

            Console.WriteLine($"Bekezdések: {bekezdesSzam} db \nMondatok: {mondatSzam} db \nSzavak: {szoSzam} db \nMagánhangzók: {maganhangzoSzam} db \nMássalhangzók: {massalhangzoSzam} db");

            NyomjBill();

            break;

        case 3:
            //ujrabeolvastatjuk
            ReadAllLines();

            //hozzafuzes szoveg vegere

            Console.Write("Adj meg egy új bekezdést a szöveg végére: ");
            string ujBekezdes = Console.ReadLine();

            if (ujBekezdes.Length > 0)
            {
                File.AppendAllText("szoveg.txt", "\n" + ujBekezdes + Environment.NewLine);
                SzovegUjraIras();
            }

            Torol();

            TeljesSzovegKiiras();


            NyomjBill();

            break;


        case 4:
            //ujrabeolvastatjuk
            ReadAllLines();

            //hozzafuzes a szoveg elejere

            Console.Write("Adj meg egy új bekezdést a szöveg elejére: ");
            string ujBekezdesElore = Console.ReadLine();

            if (ujBekezdesElore.Length > 0)
            {
                string regiSzoveg = File.ReadAllText("szoveg.txt");

                File.WriteAllText("szoveg.txt",  ujBekezdesElore + Environment.NewLine + "\n" + regiSzoveg); //environment lie nmiatt nem csuszik ossze a szoveg
                SzovegUjraIras();
            }

            Torol();

            TeljesSzovegKiiras();


            NyomjBill();

            break;


        case 0:
            //kilepes

            Console.WriteLine("Viszlát, köszönöm, hogy a programmomat használtad! :)))");

            break;

        default:
            Konzol.Hiba("Hibás menüpont!");

            NyomjBill();

            Torol();

            break;
    }
}
while (menupont != 0);