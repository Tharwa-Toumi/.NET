using System;
using System.Collections.Generic;
using System.Text;

namespace TuncoverAdmin.Models
{
    public class Avis
    {
        public int IdAvis { get; set; }
        public int Note { get; set; }           // 1 à 5
        public string Commentaire { get; set; }
        public DateTime DateAvis { get; set; } = DateTime.Now;
        public string Statut { get; set; } = "en_attente";
        public int IdTouriste { get; set; }
        public int IdArtisan { get; set; }

        // Navigation
        public string NomTouriste { get; set; }
        public string NomArtisan { get; set; }
    }
}
