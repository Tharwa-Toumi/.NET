using System;
using System.Collections.Generic;
using System.Windows;
using Oracle.ManagedDataAccess.Client;
using TuncoverAdmin.Services;

namespace TuncoverAdmin.Views
{
    public partial class ReservationPage : Window
    {
        public ReservationPage()
        {
            InitializeComponent();
            ChargerReservations();
        }

        private void ChargerReservations()
        {
            List<ReservationModel> liste = new List<ReservationModel>();
            try
            {
                using (OracleConnection conn = DatabaseService.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT 
    r.statut_paiement, 
    r.date_reservation, 
    e.titre,
    u_t.nom AS nom_t, 
    u_a.nom AS nom_a
FROM RESERVATION r
JOIN EXPERIENCE e ON r.id_experience = e.id_experience
JOIN TOURISTE t ON r.id_touriste = t.id_user
JOIN UTILISATEUR u_t ON t.id_user = u_t.id_user
JOIN ARTISAN a ON e.id_user = a.id_user
JOIN UTILISATEUR u_a ON a.id_user = u_a.id_user";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    using (OracleDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string s = dr["statut_paiement"].ToString();
                            liste.Add(new ReservationModel
                            {
                                NomTouriste = dr["nom_t"].ToString(),
                                NomArtisan = dr["nom_a"].ToString(),
                                TitreExperience = dr["titre"].ToString(),
                                DateResLabel = Convert.ToDateTime(dr["date_reservation"]).ToString("dd/MM/yyyy"),
                                Status = s,
                                StatusColor = (s.ToLower() == "payé") ? "#4CAF50" : "#FF9800"
                            });
                        }
                    }
                }
                ItemsReservations.ItemsSource = liste;
            }
            catch (Exception ex) { MessageBox.Show("Erreur Oracle : " + ex.Message); }
        }
    }

    public class ReservationModel
    {
        public string NomTouriste { get; set; }
        public string NomArtisan { get; set; }
        public string TitreExperience { get; set; }
        public string DateResLabel { get; set; } 
        public string Status { get; set; }
        public string StatusColor { get; set; }
    }
}