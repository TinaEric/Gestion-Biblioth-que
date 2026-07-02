using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace GestionBibliotheque
{
    public partial class sinscrire : Form
    {
        private DatabaseConnection dbconnection;

        private Point mouseOffset;
        private bool isDragging = false;
        public sinscrire()
        {
            InitializeComponent();
            dbconnection = new DatabaseConnection();

            this.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    isDragging = true;
                    mouseOffset = e.Location;
                }
            };

            this.MouseMove += (s, e) =>
            {
                if (isDragging)
                {
                    this.Left = e.X + this.Left - mouseOffset.X;
                    this.Top = e.Y + this.Top - mouseOffset.Y;
                }
            };

            this.MouseUp += (s, e) =>
            {
                isDragging = false;
            };
        }

        private void btn_enregistre_Click(object sender, EventArgs e)
        {
            string email = email_sinscrire.Text.Trim();
            string nom = nom_sinscrire.Text.Trim();
            string password = mdp_sinscrire.Text.Trim();
            string Role = "Bibliothecaire";
            if (admin.Checked)
            {
                Role = "Administrateur";
            }

            if ((!biblio.Checked && !admin.Checked) || email == "" || nom == "" || password == "")
            {
                MessageBox.Show("Veuillez remplir les champs vide...", "Champ vide", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    using (MySqlConnection connection = dbconnection.GetConnection())
                    {
                        if (connection.State == ConnectionState.Open)
                        {
                            string query = "SELECT mdp , role, email_User FROM utilisateur WHERE nomUser = @username";
                            using (MySqlCommand command = new MySqlCommand(query, connection))
                            {
                                command.Parameters.AddWithValue("@username", nom);
                                using (MySqlDataReader reader = command.ExecuteReader())
                                {
                                    if (reader.Read()) // si existe
                                    {
                                        MessageBox.Show("Votre compte existe déjà!", "Confusion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        reader.Close();
                                        return;
                                    }
                                    reader.Close();
                                }
                            }
                            string insertData = "INSERT INTO utilisateur(nomUser, mdp, role, email_User) VALUES(@nom, @mdp, @role, @email)";
                            using (MySqlCommand insertCmd = new MySqlCommand(insertData, connection))
                            {
                                insertCmd.Parameters.AddWithValue("@nom", nom);
                                insertCmd.Parameters.AddWithValue("@mdp", password);
                                insertCmd.Parameters.AddWithValue("@role", Role);
                                insertCmd.Parameters.AddWithValue("@email", email);

                                int rowsAffected = insertCmd.ExecuteNonQuery();
                                if (rowsAffected > 0)
                                {
                                    InfoUser info = new InfoUser(nom, email, Role);
                                    info.Show();
                                    this.Hide();
                                }
                                else
                                {
                                    MessageBox.Show("Echec de l'enregistrement.", "Echoué", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                       else
                        {
                            MessageBox.Show("Connexion à la base de données échouée! \n", "Base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur:" + ex, "Grand Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void vueMdp_Click(object sender, EventArgs e)
        {
            if (mdp_sinscrire.PasswordChar == '\0')
            {
                mdp_sinscrire.PasswordChar = '*';
                vueMdp.Image = Image.FromFile("D:\\Project C-sharp\\Icone\\oeil-croise.png");
            }
            else
            {
                mdp_sinscrire.PasswordChar = '\0';
                vueMdp.Image = Image.FromFile("D:\\Project C-sharp\\Icone\\oeil.png");
            }
        }

        private void quite_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void minimise_btn_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btn_sinscrire_Click(object sender, EventArgs e)
        {
            seconnecter login = new();
            login.Show();
            this.Hide();
        }

        private void sinscrire_Load(object sender, EventArgs e)
        {

        }
    }
}
