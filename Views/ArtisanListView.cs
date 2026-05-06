using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Oracle.ManagedDataAccess.Client;
using TuncoverAdmin.Services;

namespace TuncoverAdmin.Views
{
    public partial class ArtisanListView : Window
    {
        private List<ArtisanRow> _tousLesArtisans = new List<ArtisanRow>();

        public ArtisanListView()
        {
            InitializeComponent();
            Loaded += (s, e) => ChargerArtisans();
        }

        private void ChargerArtisans()
        {
            _tousLesArtisans.Clear();
            try
            {
                using (OracleConnection conn = DatabaseService.GetConnection())
                {
                    conn.Open();
                    string sql = @"SELECT u.id_user, u.nom, u.prenom, u.email,
                                          a.specialite, a.region, a.statut_validation
                                   FROM ARTISAN a
                                   JOIN UTILISATEUR u ON a.id_user = u.id_user
                                   ORDER BY u.nom";

                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    using (OracleDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string nom = r["nom"].ToString();
                            string prenom = r["prenom"].ToString();
                            string statut = r["statut_validation"].ToString();

                            _tousLesArtisans.Add(new ArtisanRow
                            {
                                IdUser = Convert.ToInt32(r["id_user"]),
                                NomComplet = $"{prenom} {nom}",
                                Initiales = $"{prenom[0]}{nom[0]}".ToUpper(),
                                Email = r["email"].ToString(),
                                Specialite = r["specialite"].ToString(),
                                Region = r["region"].ToString(),
                                Statut = statut,
                                StatutLabel = statut == "valide" ? "Validé" : "En attente",
                                BadgeCouleur = statut == "valide" ? "#E8F5ED" : "#FDF0E8",
                                BadgeTexte = statut == "valide" ? "#1E7A44" : "#C2622A"
                            });
                        }
                    }
                }
                AppliquerFiltre();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "TunCover",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AppliquerFiltre()
        {
            // VERIFICATION CRITIQUE : Si l'UI n'est pas encore chargée, on sort
            if (txtRecherche == null || cmbStatut == null || listArtisans == null)
                return;

            string recherche = txtRecherche.Text.ToLower();
            if (recherche == "rechercher un artisan...") recherche = "";

            string filtreStatut = "Tous les statuts";
            if (cmbStatut.SelectedItem is System.Windows.Controls.ComboBoxItem item)
            {
                filtreStatut = item.Content?.ToString() ?? "Tous les statuts";
            }

            var resultats = _tousLesArtisans.Where(a =>
            {
                bool matchRecherche = string.IsNullOrEmpty(recherche)
                    || a.NomComplet.ToLower().Contains(recherche)
                    || a.Specialite.ToLower().Contains(recherche)
                    || a.Region.ToLower().Contains(recherche);

                bool matchStatut = filtreStatut == "Tous les statuts"
                    || (filtreStatut == "Validé" && a.Statut == "valide")
                    || (filtreStatut == "En attente" && a.Statut == "en_attente");

                return matchRecherche && matchStatut;
            }).ToList();

         
            listArtisans.ItemsSource = resultats;

            if (pnlVide != null)
            {
                pnlVide.Visibility = resultats.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void TxtRecherche_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtRecherche.Text == "Rechercher un artisan...")
            {
                txtRecherche.Text = "";
                txtRecherche.Foreground = System.Windows.Media.Brushes.Black;
            }
        }

        private void TxtRecherche_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRecherche.Text))
            {
                txtRecherche.Text = "Rechercher un artisan...";
                txtRecherche.Foreground = System.Windows.Media.Brushes.Gray;
            }
        }

        private void TxtRecherche_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
            => AppliquerFiltre();

        private void CmbStatut_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
            => AppliquerFiltre();

        private void ModifierStatutArtisan(int idUser, string nouveauStatut)
        {
            try
            {
                using (OracleConnection conn = DatabaseService.GetConnection())
                {
                    conn.Open();
                    string sql = "UPDATE ARTISAN SET statut_validation = :statut WHERE id_user = :id";

                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("statut", nouveauStatut));
                        cmd.Parameters.Add(new OracleParameter("id", idUser));

                        cmd.ExecuteNonQuery();
                        MessageBox.Show($"L'artisan est désormais {nouveauStatut}.", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                
                ChargerArtisans();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la mise à jour : " + ex.Message);
            }
        }
        private void ArtisanRow_Click(object sender, MouseButtonEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is ArtisanRow artisan)
            {
                // Demander à l'admin s'il veut valider cet artisan
                if (artisan.Statut == "en_attente")
                {
                    var result = MessageBox.Show($"Voulez-vous valider {artisan.NomComplet} ?",
                        "Validation Artisan", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        ModifierStatutArtisan(artisan.IdUser, "valide");
                    }
                }
                else
                {
                    MessageBox.Show($"L'artisan {artisan.NomComplet} est déjà validé.");
                }
            }
        }

        private void BtnAjouter_Click(object sender, RoutedEventArgs e)
        {
            // On commente temporairement
            // var detail = new ArtisanDetailWindow(0); 
            // detail.ShowDialog();
            // ChargerArtisans();

            MessageBox.Show("Fonctionnalité d'ajout bientôt disponible.");
        }
        private void BtnRetour_Click(object sender, RoutedEventArgs e) => this.Close();
        private void BtnFermer_Click(object sender, RoutedEventArgs e) => this.Close();
    }

    public class ArtisanRow
    {
        public int IdUser { get; set; }
        public string NomComplet { get; set; }
        public string Initiales { get; set; }
        public string Email { get; set; }
        public string Specialite { get; set; }
        public string Region { get; set; }
        public string Statut { get; set; }
        public string StatutLabel { get; set; }
        public string BadgeCouleur { get; set; }
        public string BadgeTexte { get; set; }
    }
}
