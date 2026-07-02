using GestionBibliotheque.Adherent;
using GestionBibliotheque.composant;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static GestionBibliotheque.InfoUser;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace GestionBibliotheque.Deconnecter
{
    public partial class sinscrireDeco : Form
    {
        private DatabaseConnection dbconnection;

        private Point mouseOffset;
        private bool isDragging = false;
        public sinscrireDeco()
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
                                    droitUser.roleUser = Role;
                                    Accueil menu = new Accueil();
                                    menu.diriger();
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
           this.Close();
        }

        private void minimise_btn_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        public static int BookX, BookY;
        private void btn_sinscrire_Click(object sender, EventArgs e)
        { 
            Form modalBackground = new Form();
            using (seconnecter login = new())
            {
                Accueil acc = new Accueil();
                modalBackground.StartPosition = FormStartPosition.CenterScreen;
                modalBackground.FormBorderStyle = FormBorderStyle.None;
                modalBackground.Opacity = 0.3d;
                modalBackground.BackColor = Color.Black;
                modalBackground.Size = acc.Size;
                modalBackground.Location = acc.Location;
                modalBackground.ShowInTaskbar = false;
                modalBackground.Show();
                this.Hide();
                login.Owner = modalBackground;

                BookX = acc.Location.X;
                BookY = acc.Location.Y;
                login.ShowDialog();
                modalBackground.Dispose();
            }
        }

      

        private void sinscrireDeco_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
        }
    }
}