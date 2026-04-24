namespace ConsoleApp15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> jeladasok = new List<string>();
            StreamReader sr = new StreamReader("jeladas.txt");
            string sor;
            while (!sr.EndOfStream)
            {
                sor = sr.ReadLine();
                jeladasok.Add(sor);
            }
            sr.Close();

            //2.feladat)
            if (jeladasok.Count > 0)
            {
               
                string utolsoSor = jeladasok[jeladasok.Count - 1];

                string[] adatok = utolsoSor.Split('\t');

                string rendszam = adatok[0];
                string idopont = $"{adatok[1]}:{adatok[2]}";

                Console.WriteLine("2. feladat:");
                Console.WriteLine($"Az utolsó jeladás időpontja {idopont}, a jármű rendszáma {rendszam}");


                //3.feladat)
                if (jeladasok.Count > 0)
                {
                    string[] elsoSorAdatai = jeladasok[0].Split('\t');
                    string keresettRendszam = elsoSorAdatai[0];

                    Console.WriteLine($"Az első jármű: {keresettRendszam}");
                    Console.WriteLine("Jeladásainak időpontjai:");
                    for (int i = 0; i < jeladasok.Count; i++)
                    {
                        string[] aktualisAdatok = jeladasok[i].Split('\t');

                        
                        if (aktualisAdatok[0] == keresettRendszam)
                        {
                            
                            Console.Write($"{aktualisAdatok[1]}:{aktualisAdatok[2]} ");
                        }
                    }
                }


                //4.feladat)

               
                Console.WriteLine("4. feladat: ");
                Console.Write("Kérem, adja meg az órát: ");
                int megadottOra = int.Parse(Console.ReadLine());
                Console.Write("Kérem, adja meg a percet: ");
                int megadottPerc = int.Parse(Console.ReadLine());

                int db = 0;
                for (int i = 0; i < jeladasok.Count; i++)
                {
                    
                    string[] sorElemei = jeladasok[i].Split('\t');

                    int aktualisOra = int.Parse(sorElemei[1]);
                    int aktualisPerc = int.Parse(sorElemei[2]);

                    if (aktualisOra == megadottOra && aktualisPerc == megadottPerc)
                    {
                        db++;
                    }
                }

                Console.WriteLine($"A jeladások száma: {db} ");

                //5.feladat)

              
                int maxSebesseg = 0;
                for (int i = 0; i < jeladasok.Count; i++)
                {
                    string[] aktadatok = jeladasok[i].Split('\t');
                    int aktualisSeb = int.Parse(aktadatok[3]); 

                    if (aktualisSeb > maxSebesseg)
                    {
                        maxSebesseg = aktualisSeb;
                    }
                }

                Console.WriteLine("5. feladat");
                Console.WriteLine($"A legnagyobb sebesség km/h: {maxSebesseg}");

               
                Console.Write("A járművek: ");
                for (int i = 0; i < jeladasok.Count; i++)
                {
                    string[] aktadatok = jeladasok[i].Split('\t');
                    int aktualisSeb = int.Parse(aktadatok[3]);

                    if (aktualisSeb == maxSebesseg)
                    {
                        Console.Write($"{aktadatok[0]} ");
                       
                    }
                    
                }
                

                //6.feladat)
            }
        }
    }
}
