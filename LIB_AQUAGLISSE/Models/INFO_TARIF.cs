using System;
using System.Collections.Generic;
using System.Text;

namespace LIB_AQUAGLISSE.Models;

public class INFO_TARIF
{
    public int Id { get; set; }
    public int Prix { get; set; }
    public int Id_formule { get; set; }
    public int Id_bateau { get; set; }
    public string Libelle { get; set; }
    public bool Carburant { get; set; }
    public string Image_bateau { get; set; }
    public int Place { get; set; }
    public decimal Taille { get; set; }
    public string Type { get; set; }
    public string Nom { get; set; }

    public int Temps { get; set; }
}
