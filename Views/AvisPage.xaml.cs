using System;
using System.Collections.Generic;
using System.Windows;
using Oracle.ManagedDataAccess.Client;
using TuncoverAdmin.Services;

namespace TuncoverAdmin.Views
{
    public partial class AvisPage : Window
    {
        public AvisPage()
        {
            InitializeComponent(); 
            TxtDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            ChargerAvis();
        }

        private void ChargerAvis()
        {
            List<AvisModel> liste = new List<AvisModel>();
            try
            {
                using (OracleConnection conn = DatabaseService.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT a.note, a.commentaire, u.nom FROM AVIS a JOIN UTILISATEUR u ON a.id_touriste = u.id_user";
                    OracleCommand cmd = new OracleCommand(sql, conn);
                    using (OracleDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            liste.Add(new AvisModel
                            {
                                NomTouriste = dr["nom"].ToString(),
                                Comment = dr["commentaire"].ToString(),
                                RatingStars = new string('★', Convert.ToInt32(dr["note"]))
                            });
                        }
                    }
                }
                ItemsAvis.ItemsSource = liste; 
            }
            catch (Exception ex) { MessageBox.Show("Erreur : " + ex.Message); }
        }

        
        private void BtnValider_Click(object sender, RoutedEventArgs e) { }
        private void BtnSupprimer_Click(object sender, RoutedEventArgs e) { }
    }

    public class AvisModel
    {
        public string NomTouriste { get; set; }
        public string Comment { get; set; }
        public string RatingStars { get; set; }
    }
}