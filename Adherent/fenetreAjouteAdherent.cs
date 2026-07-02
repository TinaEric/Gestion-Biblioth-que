using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using MySql.Data;

namespace GestionBibliotheque.Adherents
{
    public partial class fenetreAjouteAdherent : Form
    {
        private DatabaseConnection dbconnection;


        public fenetreAjouteAdherent()
        {
            InitializeComponent();
            dbconnection = new DatabaseConnection();
            activite_adherent.Items.AddRange(new object[] { "Etudiant", "Travailleur" });
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void minimise_btn_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void quite_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void btn_ajout_adherent_Click(object sender, EventArgs e)
        {
            string Nom = nom_adherent.Text;
            string Email = email_adherent.Text;
            string PrincipalActivity = activite_adherent.Text.ToString();
            string Adresse = adresse_adherent.Text;
            string Telephone = tel_adherent.Text;

            if (string.IsNullOrWhiteSpace(Nom) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(PrincipalActivity) || string.IsNullOrWhiteSpace(Adresse) || string.IsNullOrWhiteSpace(Telephone))
            {
                MessageBox.Show("Veuillez remplir tous les champs correctement.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                try
                {
                    using (MySqlConnection connection = dbconnection.GetConnection())
                    {
                        if (connection.State == ConnectionState.Open)
                        {
                            string query = "INSERT INTO adherent(NomAdherent,Email,principal_Activity,Adresse,telephone)VALUES(@NomAdherent,@Email,@principal_Activity,@Adresse,@telephone)";
                            using (MySqlCommand cmd = new MySqlCommand(query, connection))
                            {
                                cmd.Parameters.AddWithValue("@NomAdherent", Nom);
                                cmd.Parameters.AddWithValue("@Email", Email);
                                cmd.Parameters.AddWithValue("@principal_Activity", PrincipalActivity);
                                cmd.Parameters.AddWithValue("@Adresse", Adresse);
                                cmd.Parameters.AddWithValue("@telephone", Telephone);

                                cmd.ExecuteNonQuery();
                            }
                            MessageBox.Show("Adherent ajouté avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            adherentPage adherentPage = new adherentPage();
                            this.Hide();
                            adherentPage.AfficherAdherent();
                        }
                    }
                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de l'ajout de l'adherent:" + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            // Nettoyage des champs
            nom_adherent.Clear();
            email_adherent.Clear();
            activite_adherent.SelectedIndex = -1;
            adresse_adherent.Clear();
            tel_adherent.Clear();
          
        }



       

        private void Btn_annuler_adherent_Click(object sender, EventArgs e)
        {
            nom_adherent.Clear();
            email_adherent.Clear();
            activite_adherent.SelectedIndex = -1;
            adresse_adherent.Clear();
            tel_adherent.Clear();
        }
    }
}
