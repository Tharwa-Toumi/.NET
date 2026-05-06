using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using Oracle.ManagedDataAccess.Client;
using TuncoverAdmin.Services;

namespace TuncoverAdmin.Views
{
    public partial class MainWindow : Window
    {
        public string AdminNom { get; set; } = "Admin";
        public string AdminNiveau { get; set; } = "super_admin";

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            txtDate.Text = DateTime.Now.ToString("dddd dd MMMM yyyy",
                new System.Globalization.CultureInfo("fr-FR"));

            txtAdminNom.Text = AdminNom;
            txtAdminNiveau.Text = AdminNiveau;

            var parts = AdminNom.Split(' ');
            txtAdminInitiales.Text = parts.Length >= 2
                ? $"{parts[0][0]}{parts[1][0]}".ToUpper()
                : AdminNom.Substring(0, Math.Min(2, AdminNom.Length)).ToUpper();

            ChargerStatistiques();
            ChargerArtisansRecents();
            ChargerTouristesRecents();
        }

        // ── Statistiques ────────────────────────────────────────────
        private void ChargerStatistiques()
        {
            try
            {
                using (OracleConnection conn = DatabaseService.GetConnection())
                {
                    conn.Open();

                    int artisansEnAttente = LireScalar(conn,
                        "SELECT COUNT(*) FROM ARTISAN WHERE statut_validation = 'en_attente'");

                    int experiences = LireScalar(conn,
                        "SELECT COUNT(*) FROM EXPERIENCE WHERE statut = 'actif'");

                    int reservations = LireScalar(conn,
                        "SELECT COUNT(*) FROM RESERVATION WHERE statut_paiement = 'en_attente'");

                    int avis = LireScalar(conn,
                        "SELECT COUNT(*) FROM AVIS WHERE statut = 'en_attente'");

                    txtArtisansAValider.Text = artisansEnAttente.ToString();
                    txtExperiences.Text = experiences.ToString();
                    txtReservations.Text = reservations.ToString();
                    txtAvis.Text = avis.ToString();

                    txtBadgeArtisans.Text = artisansEnAttente.ToString();
                    txtBadgeReservations.Text = reservations.ToString();

                    txtTendanceArtisans.Text = artisansEnAttente > 0
                        ? $"↑ {artisansEnAttente} en attente de validation" : "Aucun en attente";
                    txtTendanceExp.Text = $"{experiences} disponibles";
                    txtTendanceRes.Text = reservations > 0
                        ? $"↑ {reservations} à traiter" : "Aucune en attente";
                    txtTendanceAvis.Text = avis > 0
                        ? $"↑ {avis} à modérer" : "Aucun en attente";
                }
            }
            catch (Exception ex)
            {
                AfficherErreur("Impossible de charger les statistiques : " + ex.Message);
                txtArtisansAValider.Text = txtExperiences.Text =
                    txtReservations.Text = txtAvis.Text = "?";
            }
        }

        // ── Artisans récents ────────────────────────────────────────
        private void ChargerArtisansRecents()
        {
            var liste = new List<ArtisanItem>();
            try
            {
                using (OracleConnection conn = DatabaseService.GetConnection())
                {
                    conn.Open();
                    string sql = @"SELECT * FROM (
                               SELECT u.nom, u.prenom, a.specialite, a.region, a.statut_validation
                               FROM ARTISAN a
                               JOIN UTILISATEUR u ON a.id_user = u.id_user
                               ORDER BY u.id_user DESC
                           ) WHERE ROWNUM <= 5";

                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string nom = reader["nom"].ToString();
                            string prenom = reader["prenom"].ToString();
                            string statut = reader["statut_validation"].ToString();

                            liste.Add(new ArtisanItem
                            {
                                NomComplet = $"{prenom} {nom}",
                                Initiales = $"{prenom[0]}{nom[0]}".ToUpper(),
                                Detail = $"{reader["specialite"]} · {reader["region"]}",
                                Statut = statut == "valide" ? "Validé" : "En attente",
                                BadgeCouleur = statut == "valide" ? "#E8F5ED" : "#FDF0E8",
                                BadgeTexte = statut == "valide" ? "#1E7A44" : "#C2622A"
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AfficherErreur("Erreur artisans : " + ex.Message);
            }

            listArtisansRecents.ItemsSource = liste;
        }

        // ── Touristes récents ───────────────────────────────────────
        private void ChargerTouristesRecents()
        {
            var liste = new List<TouristeItem>();
            try
            {
                using (OracleConnection conn = DatabaseService.GetConnection())
                {
                    conn.Open();
                    string sql = @"SELECT * FROM (
                               SELECT u.nom, u.prenom, t.nationalite, t.langues_parlees
                               FROM TOURISTE t
                               JOIN UTILISATEUR u ON t.id_user = u.id_user
                               ORDER BY u.id_user DESC
                           ) WHERE ROWNUM <= 5";

                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string nom = reader["nom"].ToString();
                            string prenom = reader["prenom"].ToString();

                            liste.Add(new TouristeItem
                            {
                                NomComplet = $"{prenom} {nom}",
                                Initiales = $"{prenom[0]}{nom[0]}".ToUpper(),
                                Detail = $"{reader["nationalite"]} · {reader["langues_parlees"]}"
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AfficherErreur("Erreur touristes : " + ex.Message);
            }

            listTouristesRecents.ItemsSource = liste;
        }

        // ── Utilitaires ─────────────────────────────────────────────
        private int LireScalar(OracleConnection conn, string sql)
        {
            using (OracleCommand cmd = new OracleCommand(sql, conn))
                return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private void AfficherErreur(string message)
        {
            pnlErreur.Visibility = Visibility.Visible;
            txtErreur.Text = "⚠ " + message;
        }

        // ── Navigation ──────────────────────────────────────────────
        private void BtnArtisans_Click(object sender, RoutedEventArgs e)
        {
            new ArtisanListView().Show();
        }

        private void BtnExperiences_Click(object sender, RoutedEventArgs e)
        {
            new ExperienceView().Show();
        }

        private void BtnEvenements_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Module Événements — à venir", "TunCover",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnTouristes_Click(object sender, RoutedEventArgs e)
        {
            new TouristExperienceView().Show();
        }

        private void BtnReservations_Click(object sender, RoutedEventArgs e)
        {
            new ReservationPage().Show();
        }

        private void BtnAvis_Click(object sender, RoutedEventArgs e)
        {
            new AvisPage().Show();
        }

        private void BtnDeconnexion_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Voulez-vous vous déconnecter ?",
                "TunCover — Déconnexion", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                new LoginWindow().Show();
                this.Close();
            }
        }

        private void BtnFermer_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

    // ── Modèles ──────────────────────────────────────────────────────
    public class ArtisanItem
    {
        public string NomComplet { get; set; }
        public string Initiales { get; set; }
        public string Detail { get; set; }
        public string Statut { get; set; }
        public string BadgeCouleur { get; set; }
        public string BadgeTexte { get; set; }
    }

    public class TouristeItem
    {
        public string NomComplet { get; set; }
        public string Initiales { get; set; }
        public string Detail { get; set; }
    }
}