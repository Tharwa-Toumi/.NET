using System;
using System.Windows;
using Oracle.ManagedDataAccess.Client; // On garde bien Oracle
using TuncoverAdmin.Services;

namespace TuncoverAdmin.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            // Nettoyage automatique du champ email au clic
            txtEmail.GotFocus += (s, e) => { if (txtEmail.Text == "Email") txtEmail.Text = ""; };
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(email) || email == "Email" || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "TunCover", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (OracleConnection conn = DatabaseService.GetConnection())
                {
                    conn.Open();

                    // CORRECTION 1 : Utilisation de : au lieu de @ pour Oracle
                    // CORRECTION 2 : Vérification de la casse des tables (souvent majuscules dans Oracle)
                    string sql = @"SELECT u.nom, u.prenom, a.niveau_acces 
                                   FROM UTILISATEUR u
                                   INNER JOIN ADMINISTRATEUR a ON u.id_user = a.id_user
                                   WHERE u.email = :email AND u.mot_de_passe = :pwd";

                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        // CORRECTION 3 : Utilisation des paramètres Oracle spécifiquement
                        cmd.Parameters.Add(new OracleParameter("email", email));
                        cmd.Parameters.Add(new OracleParameter("pwd", password));

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string nomComplet = $"{reader["prenom"]} {reader["nom"]}";
                                string niveau = reader["niveau_acces"].ToString();

                                // Succès : On passe les infos à la MainWindow
                                MainWindow mainWin = new MainWindow();
                                mainWin.AdminNom = nomComplet;
                                mainWin.AdminNiveau = niveau;

                                mainWin.Show();
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Identifiants incorrects ou accès refusé.",
                                                "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur de connexion Oracle : " + ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}