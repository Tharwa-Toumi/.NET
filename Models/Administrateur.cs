using System;
using System.Collections.Generic;
using System.Text;

namespace TuncoverAdmin.Models
{
    public class Administrateur : Utilisateur
    {
        public string NiveauAcces { get; set; } = "standard";
    }
}
