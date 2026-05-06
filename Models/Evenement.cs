using System;
using System.Collections.Generic;
using System.Text;

namespace TuncoverAdmin.Models
{
    public class Evenement
    {
        public int IdEvenement { get; set; }
        public string Titre { get; set; }
        public string Description { get; set; }
        public DateTime DateEvent { get; set; }
        public string Lieu { get; set; }
        public int NbPlaces { get; set; }
        public decimal Prix { get; set; }
        public string Statut { get; set; } = "en_attente";
        public int IdUser { get; set; }

        // Navigation
        public string NomArtisan { get; set; }
    }
}
