using MySql.Data;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Formats.Tar;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static GestionBibliotheque.InfoUser;

namespace GestionBibliotheque
{
    public partial class sedeconnecter : Form
    {
        private DatabaseConnection dbconnection;
        public sedeconnecter()
        {
            InitializeComponent();
            dbconnection = new DatabaseConnection();
        }

        private void btn_seconnecter_Click(object sender, EventArgs e)
        {
            string username = nom_seconnecter.Text;
            string password = mdp_seconnecter.Text;
            if (username == "" || password == "")
            {
                MessageBox.Show("Veuillez remplir les champs vide...", "Champ vide", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                using (MySqlConnection connection = dbconnection.GetConnection())
                {
                    try
                    {
                        string query = "SELECT mdp , role,email_User FROM utilisateur WHERE nomUser = @username";
                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@username", username);
                            using (MySqlDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string storePassword = reader["mdp"].ToString();
                                    string role = reader["role"].ToString();
                                    string email = reader["email_User"].ToString();
                                    if (password == storePassword)
                                    {
                                        // InfoUser info = new InfoUser(username, email, role);
                                        //info.Show();
                                        //this.Hide(); 
                                        droitUser.roleUser = role;
                                        Accueil accueil = new Accueil();
                                        accueil.Activate();
                                        accueil.diriger();
                                        this.Close();
                                    }
                                    else
                                    {
                                        MessageBox.Show("Votre Mot de passe est incorrect!", "Mot de passe incorrect", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Nous ne pouvons pas trouver votre compte!", "Compte introuvable", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                }
                                reader.Close();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur de connexion à la Base de données:" + ex, "Grand Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void quite_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
        public static int BookX, BookY;
        private void btn_sinscrire_Click(object sender, EventArgs e)
        {
            Form modalBackground = new Form();
            using (sinscrire sinscrire = new sinscrire())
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
                sinscrire.Owner = modalBackground;

                BookX = acc.Location.X;
                BookY = acc.Location.Y;
                sinscrire.ShowDialog();
                modalBackground.Dispose();
            }
        }

        private void vueMdp_Click(object sender, EventArgs e)
        {
            if (mdp_seconnecter.PasswordChar == '\0')
            {
                mdp_seconnecter.PasswordChar = '*';
                vueMdp.Image = Image.FromFile("D:\\Project C-sharp\\Icone\\oeil-croise.png");
            }
            else
            {
                mdp_seconnecter.PasswordChar = '\0';
                vueMdp.Image = Image.FromFile("D:\\Project C-sharp\\Icone\\oeil.png");
            }
        }

        private void minimise_btn_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void sedeconnecter_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
        }
    }
}
