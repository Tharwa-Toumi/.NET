using System;
using System.Collections.Generic;
using System.Text;

namespace TuncoverAdmin.Models
{
    public class Utilisateur
    {
        public int IdUser { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string MotDePasse { get; set; }
        public DateTime DateInscription { get; set; } = DateTime.Now;
        public string Statut { get; set; } = "actif";

        public string NomComplet => $"{Prenom} {Nom}";
    }
}
