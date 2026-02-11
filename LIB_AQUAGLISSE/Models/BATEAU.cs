using System;
using System.Collections.Generic;
using System.Text;

namespace LIB_AQUAGLISSE.Models
{
    public class BATEAU
    {
        public int Id { get; set; }
        public string Nom {  get; set; }
        public decimal Taille { get; set; }
        public string Type { get; set; }
        public int Place {  get; set; }
        public string Image {  get; set; }
    }
}
