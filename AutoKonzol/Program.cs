using AutoKonzol;

class Program
{
    static void Main(string[] args)
    {
        string filepath = "source/carsData.csv";
        
        try
        {
            FileManager.Read(filepath);
        }
        catch (FileNotFoundException FileEx)
        {
            Console.WriteLine(FileEx);
        }

        var auto = Auto.AutoLista[0];

        Console.WriteLine(auto.ToString());

        Feladatok();
    }

    static void Feladatok()
    {
        //5. feladat
        int otodikFeladat = Auto.AutoLista.Where(a => a.Gyarto.GyartoNev == "Rolls-Royce" && a.Karosszeria.KarosszeriaNev == "Sedan" && a.HengerekSzama == 8).Count();

        Console.WriteLine($"5. Feladat - 8 hengeres, Rolls-Royce sedanok száma az adott időszakban: {otodikFeladat} db");

        //6. feladat
        Auto legdragabb = Auto.AutoLista.MaxBy(a => a.Ar);

        Console.WriteLine($"6. Feladat - A legrágább autó\n{legdragabb.ToString()}\n\tÁra (HUF): {(legdragabb.Ar * 248.02):F0}");

        //7. feladat
        List<Auto> formaegy = Auto.AutoLista.Where(a => a.Gyarto.GyartoNev == "Ferrari" || a.Gyarto.GyartoNev == "Aston Martin").ToList();

        var sorok = formaegy.Select(a => $"{a.Azonosito};{a.Gyarto.GyartoNev};{a.Modell};{a.Evjarat};{a.KilometeroraAllas}");

        File.WriteAllLines("forma-1.txt", sorok);

        Console.WriteLine("7. Feladat - Adatok fájlba írása");
    }
}