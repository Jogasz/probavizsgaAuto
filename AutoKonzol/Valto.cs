using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKonzol;

public class Valto
{
    public static List<Valto> ValtoLista = new();
    public int ValtoID { get; set; }
    public string ValtoNev { get; set; } = string.Empty;

    public Valto(int id, string nev)
    {
        ValtoID = id;
        ValtoNev = nev;
    }
}