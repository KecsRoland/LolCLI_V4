using System.Security.Cryptography.X509Certificates;

namespace LolCLI_V4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Hos> Hosok = new List<Hos>();

            string[] adatok = File.ReadAllLines("champions2017_V4.txt");

            for (int i = 1; i < adatok.Length; i++)
            {
                Hosok.Add(new Hos(adatok[i]));
            }

            foreach (var item in Hosok)
            {
                Console.WriteLine(item.ToString());
            }

            Console.WriteLine(" ");

            //Hány hős található
            Console.WriteLine($"Hősök száma: {Hosok.Count}");

            //Adott hős adtait kiírni
            bool talalt = false;

            while (true)
            {
                Console.WriteLine("Adja meg egy hős nevét:");
                string hosnev = Console.ReadLine();

                for (int i = 0; i < Hosok.Count; i++)
                {
                    if(hosnev == Hosok[i].Name)
                    {
                        Console.WriteLine($"{Hosok[i].Name} adatai: HP:{Hosok[i].HP} Sebzés:{Hosok[i].Attackdamage}");
                        talalt = true;
                        break;
                    }
                }
                if (!talalt)
                {
                    Console.WriteLine("A hős nem található");
                }
                else
                {
                    break;
                }
            }

            //Adott dmg kiszámolása
            int szint = 5;

            string legkisebbnev = "";
            double legkisebbdmg = 9999999;

            for (int i = 0;i < Hosok.Count; i++)
            {
                if (Hosok[i].ADLevel(szint,Hosok[i].Attackdamage, Hosok[i].Attackdamageperlevel) < legkisebbdmg)
                {
                    legkisebbdmg = Hosok[i].ADLevel(szint, Hosok[i].Attackdamage, Hosok[i].Attackdamageperlevel);
                    legkisebbnev = Hosok[i].Name;
                }
            }

            Console.WriteLine($"5. szinten legkisebb dmg:{legkisebbnev} DMG:{legkisebbdmg}");
        }
    }
}
