using System;
using System.Collections.Generic;
using System.Text;

namespace TuncoverAdmin.Models
{
    public class Artisan : Utilisateur
    {
        public string Specialite { get; set; }
        public string Region { get; set; }
        public string Description { get; set; }
        public string StatutValidation { get; set; } = "en_attente";
        public decimal ScoreVisibilite { get; set; } = 0;

    }
}
