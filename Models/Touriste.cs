using System;
using System.Collections.Generic;
using System.Text;

namespace TuncoverAdmin.Models
{
    public class Touriste : Utilisateur
    {
        public string Nationalite { get; set; }
        public string LanguesParlees { get; set; }
    }
}
