using System;
using System.Collections.Generic;
using System.Windows;
using Oracle.ManagedDataAccess.Client;
using TuncoverAdmin.Services;

namespace TuncoverAdmin.Views
{
    public partial class TouristExperienceView : Window
    {
        public TouristExperienceView()
        {
            InitializeComponent();
            ChargerTouristes();
        }

        private void ChargerTouristes()
        {
            List<TouristeRow> touristes = new List<TouristeRow>();
            try
            {
                using (OracleConnection conn = DatabaseService.GetConnection())
                {
                    conn.Open();
                    // On récupère les infos croisées des deux tables
                    string sql = @"SELECT u.nom || ' ' || u.prenom as nom_complet, 
                                          u.email, t.nationalite, t.langues_parlees
                                   FROM UTILISATEUR u
                                   JOIN TOURISTE t ON u.id_user = t.id_user";

                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        using (OracleDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                touristes.Add(new TouristeRow
                                {
                                    NomComplet = r["nom_complet"]?.ToString(),
                                    Email = r["email"]?.ToString(),
                                    Nationalite = r["nationalite"]?.ToString(),
                                    Langues = r["langues_parlees"]?.ToString()
                                });
                            }
                        }
                    }
                }
                touristList.ItemsSource = touristes;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
    }

    public class TouristeRow
    {
        public string NomComplet { get; set; }
        public string Email { get; set; }
        public string Nationalite { get; set; }
        public string Langues { get; set; }
    }
}