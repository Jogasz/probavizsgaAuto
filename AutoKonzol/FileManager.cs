using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKonzol;

public class FileManager
{
    public static void Read(string filepath)
    {
        if (!File.Exists(filepath))
            throw new FileNotFoundException($"File was not found:\n- {filepath}");

        string[] lines = File.ReadAllLines(filepath);

        foreach (var line in lines.Skip(1))
        {
            string[] parts = line.Split(';');

            Gyarto gyarto = new Gyarto(
                int.Parse(parts[2]),
                parts[3]
            );

            if (!Gyarto.GyartoLista.Any(g => g.GyartoID == gyarto.GyartoID && g.GyartoNev == gyarto.GyartoNev))
                Gyarto.GyartoLista.Add(gyarto);

            Karosszeria karosszeria = new Karosszeria(
                int.Parse(parts[6]),
                parts[7]
            );

            if (!Karosszeria.KarosszeriaLista.Any(k => k.KarosszeriaID == karosszeria.KarosszeriaID && k.KarosszeriaNev == karosszeria.KarosszeriaNev))
                Karosszeria.KarosszeriaLista.Add(karosszeria);

            Valto valto = new Valto(
                int.Parse(parts[9]),
                parts[10]
            );

            if (!Valto.ValtoLista.Any(v => v.ValtoID == valto.ValtoID && v.ValtoNev == valto.ValtoNev))
                Valto.ValtoLista.Add(valto);

            Auto auto = new Auto(
                //Azonosito
                int.Parse(parts[0]),
                //Evjarat
                int.Parse(parts[1]),
                //Gyarto
                gyarto,
                //Modell
                parts[4],
                //KilometeroraAllas
                int.Parse(parts[5]),
                //Karoszszeria
                karosszeria,
                //HengerekSzama
                int.Parse(parts[8]),
                //Valto
                valto,
                //KulsoSzin
                parts[11],
                //BelsoSzin
                parts[12],
                //SzemelyekSzama
                int.Parse(parts[13]),
                //Ajtok
                int.Parse(parts[14]),
                //FogyasztasVarosban
                double.Parse(parts[15]),
                //FogyasztasAutopalyan
                double.Parse(parts[16]),
                //Ar
                int.Parse(parts[17])
            );

            Auto.AutoLista.Add(auto);
        }
    }
}
