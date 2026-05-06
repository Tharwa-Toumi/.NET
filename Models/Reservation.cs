using System;
using System.Collections.Generic;
using System.Text;

namespace TuncoverAdmin.Models
{
   
 public class Reservation
        {
            public int IdReservation { get; set; }
            public DateTime DateReservation { get; set; } = DateTime.Now;
            public decimal MontantPaye { get; set; }
            public string StatutPaiement { get; set; } = "en_attente";
            public string QrCode { get; set; }
            public int IdTouriste { get; set; }
            public int IdExperience { get; set; }

            // Navigation
            public string NomTouriste { get; set; }
            public string TitreExperience { get; set; }
        }

    }

