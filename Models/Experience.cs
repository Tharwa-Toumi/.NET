using System;
using System.Collections.Generic;
using System.Text;

namespace TuncoverAdmin.Models
{
    public class Experience
    {
        public int IdExperience { get; set; }
        public string Titre { get; set; }
        public string Description { get; set; }
        public decimal Prix { get; set; }
        public int Duree { get; set; }
        public string Region { get; set; }
        public string Type { get; set; }
        public int Capacite { get; set; }
        public string Statut { get; set; } = "actif";
        public int IdUser { get; set; }

        // Navigation (optionnel - pour affichage)
        public string NomArtisan { get; set; }
    }
}
