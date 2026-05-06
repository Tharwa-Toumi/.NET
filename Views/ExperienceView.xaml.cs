using System;
using System.Collections.Generic;
using System.Windows;
using Oracle.ManagedDataAccess.Client;
using TuncoverAdmin.Services;

namespace TuncoverAdmin.Views
{
    public partial class ExperienceView : Window
    {
        private int _idArtisan;

        // Constructeur flexible : fonctionne pour un seul artisan ou pour TOUS
        public ExperienceView(int idArtisan = 0, string nomArtisan = "Tous les artisans")
        {
            InitializeComponent();
            _idArtisan = idArtisan;
            lblArtisanNom.Text = $"Vue : {nomArtisan}";
            ChargerExperiences();
        }

        // --- CHARGEMENT DES DONNÉES ---
        private void ChargerExperiences()
        {
            List<ExperienceRow> experiences = new List<ExperienceRow>();
            try
            {
                using (OracleConnection conn = DatabaseService.GetConnection())
                {
                    conn.Open();
                    string sql;

                    if (_idArtisan == 0)
                    {
                        // Utilise les colonnes réelles de ton CREATE TABLE
                        sql = @"SELECT e.id_experience, e.titre, e.description, e.region, 
                               e.type, u.nom || ' ' || u.prenom as artisan_nom
                        FROM EXPERIENCE e
                        JOIN UTILISATEUR u ON e.id_user = u.id_user
                        ORDER BY e.id_experience DESC";
                    }
                    else
                    {
                        sql = @"SELECT e.id_experience, e.titre, e.description, e.region, 
                               e.type, '' as artisan_nom
                        FROM EXPERIENCE e 
                        WHERE e.id_user = :id 
                        ORDER BY e.id_experience DESC";
                    }

                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        if (_idArtisan != 0)
                            cmd.Parameters.Add(new OracleParameter("id", _idArtisan));

                        using (OracleDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                experiences.Add(new ExperienceRow
                                {
                                    // Correspondance exacte avec ton id_experience Oracle
                                    IdExp = Convert.ToInt32(r["id_experience"]),
                                    Titre = r["titre"].ToString(),
                                    // On map la Région sur la propriété "Annee" pour l'affichage visuel
                                    Annee = r["region"].ToString(),
                                    // On affiche le nom de l'artisan ou le type de projet
                                    Entreprise = r["artisan_nom"].ToString() != "" ? r["artisan_nom"].ToString() : r["type"].ToString(),
                                    Description = r["description"].ToString()
                                });
                            }
                        }
                    }
                }
                listExperiences.ItemsSource = experiences;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur Oracle : " + ex.Message, "Erreur de Synchro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // --- SUPPRESSION (CORRIGÉE) ---
        private void BtnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is ExperienceRow exp)
            {
                var result = MessageBox.Show($"Voulez-vous vraiment supprimer l'expérience : {exp.Titre} ?",
                    "Confirmation de suppression", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (OracleConnection conn = DatabaseService.GetConnection())
                        {
                            conn.Open();
                            // MODIFICATION : id_experience au lieu de id_exp pour correspondre à ton SQL
                            string sql = "DELETE FROM EXPERIENCE WHERE id_experience = :id";

                            using (OracleCommand cmd = new OracleCommand(sql, conn))
                            {
                                // On utilise exp.IdExp qui contient la valeur de id_experience
                                cmd.Parameters.Add(new OracleParameter("id", exp.IdExp));
                                cmd.ExecuteNonQuery();
                            }
                        }
                        MessageBox.Show("Expérience supprimée avec succès !");
                        ChargerExperiences(); // Rafraîchissement de la liste
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur lors de la suppression : " + ex.Message, "Erreur Oracle", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        // --- MODIFICATION ---
        private void BtnModifier_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is ExperienceRow exp)
            {
                // Une fois ExperienceFormWindow créé, décommente ce bloc :
                /*
                var dial = new ExperienceFormWindow(exp); 
                if (dial.ShowDialog() == true) {
                    ChargerExperiences();
                }
                */
                MessageBox.Show($"Modification de : {exp.Titre} (ID: {exp.IdExp})");
            }
        }

        // --- AJOUT ---
        private void BtnAjouter_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Ouverture du formulaire d'ajout d'expérience.");
            // Logique : ouvrir le formulaire avec un nouvel objet ExperienceRow
        }
    }

    // CLASSE MODÈLE
    public class ExperienceRow
    {
        public int IdExp { get; set; }
        public string Titre { get; set; }
        public string Annee { get; set; } // Utilisé pour afficher la Région dans la bulle
        public string Entreprise { get; set; }
        public string Description { get; set; }
    }
}