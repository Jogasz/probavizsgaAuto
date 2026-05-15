using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKonzol;

public class Gyarto
{
    public static List<Gyarto> GyartoLista = new();
    public int GyartoID { get; set; }
    public string GyartoNev { get; set; } = string.Empty;

    public Gyarto (int id, string nev)
    {
        GyartoID = id;
        GyartoNev = nev;
    }
}
