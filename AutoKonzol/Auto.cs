using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKonzol;

public class Auto
{
    public static List<Auto> AutoLista = new();
    public int Azonosito { get; set; }
    public int Evjarat { get; set; }
    public Gyarto Gyarto { get; set; }
    public string Modell { get; set; }
    public int KilometeroraAllas { get; set; }
    public Karosszeria Karosszeria { get; set; }
    public int HengerekSzama { get; set; }
    public Valto Valto { get; set; }
    public string KulsoSzin { get; set; }
    public string BelsoSzin { get; set; }
    public int SzemelyekSzama { get; set; }
    public int Ajtok { get; set; }
    public double FogyasztasVarosban { get; set; }
    public double FogyasztasAutopalyan { get; set; }
    public int Ar { get; set; }

    public Auto(
        int azonosito,
        int evjarat,
        Gyarto gyarto,
        string modell,
        int kilometer, 
        Karosszeria karosszeria,
        int hengerek,
        Valto valto,
        string kulsoszin,
        string belsoszin,
        int szemelyek,
        int ajtok,
        double fogyasztasvaros,
        double fogyasztaspalya,
        int ar)
    {
        Azonosito = azonosito;
        Evjarat = evjarat;
        Gyarto = gyarto;
        Modell = modell;
        KilometeroraAllas = kilometer;
        Karosszeria = karosszeria;
        HengerekSzama = hengerek;
        Valto = valto;
        KulsoSzin = kulsoszin;
        BelsoSzin = belsoszin;
        SzemelyekSzama = szemelyek;
        Ajtok = ajtok;
        FogyasztasVarosban = fogyasztasvaros;
        FogyasztasAutopalyan = fogyasztaspalya;
        Ar = ar;
    }

    public override string ToString()
    {
        double atlagFogyasztas = (FogyasztasVarosban + FogyasztasAutopalyan) / 2;
        return $"{Azonosito}. autó:\n\tGyártó - modell: {Gyarto.GyartoNev} - {Modell}\n\tFogyasztás: {atlagFogyasztas:F2} l/100 km\n\tKilométeróra állása: {KilometeroraAllas} km\n\tVáltó típusa: {Valto.ValtoNev}\n\tÁra (CAD): {Ar}";
    }
}
