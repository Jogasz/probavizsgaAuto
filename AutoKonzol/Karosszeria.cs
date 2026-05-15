using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKonzol;

public class Karosszeria
{
    public static List<Karosszeria> KarosszeriaLista = new();
    public int KarosszeriaID { get; set; }
    public string KarosszeriaNev { get; set; } = string.Empty;

    public Karosszeria(int id, string nev)
    {
        KarosszeriaID = id;
        KarosszeriaNev = nev;
    }
}