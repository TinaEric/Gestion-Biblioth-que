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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static GestionBibliotheque.InfoUser;

namespace GestionBibliotheque
{
    public partial class seconnecter : Form
    {
        private DatabaseConnection dbconnection;

        private Point mouseOffset;
        private bool isDragging = false;
  
        public seconnecter()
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
                try
                {
                    using (MySqlConnection connection = dbconnection.GetConnection())
                    {

                        if (connection.State == ConnectionState.Open)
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
                                            InfoUser info = new InfoUser(username, email, role);
                                            //droitUser.roleUser = role;
                                            info.Show();
                                            this.Hide();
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
                                    //reader.Close();
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Connexion à la base de données échouée! \n", "Base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        }
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Erreur de connexion à la base de données: \n" + ex, "Base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                   MessageBox.Show("Erreur s'est produit: \n" + ex, "Autre probleme ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void inscrire_Click(object sender, EventArgs e)
        {
            sinscrire inscrit = new sinscrire();
            inscrit.Show();
            this.Hide();
        }

        private void btn_inscrire_Click(object sender, EventArgs e)
        {
            sinscrire sinscrire = new sinscrire();
            sinscrire.Show();
            this.Hide();
        }



        private void seconnecter_Load(object sender, EventArgs e)
        {

        }

        private void quite_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void nom_seconnecter_TextChanged(object sender, EventArgs e)
        {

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

        private void btn_sinscrire_Click(object sender, EventArgs e)
        {
            sinscrire sinscrire = new sinscrire();
            sinscrire.Show();
            this.Hide();
        }

        private void minimise_btn_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
    }
}
