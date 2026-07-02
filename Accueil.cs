using GestionBibliotheque.Adherent;
using GestionBibliotheque.composant;
using GestionBibliotheque.Emprunte;
using Microsoft.VisualBasic.ApplicationServices;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static GestionBibliotheque.Adherent.parametre;
using static Mysqlx.Crud.UpdateOperation.Types;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GestionBibliotheque
{
    public partial class Accueil : Form
    {
        private DatabaseConnection dbconnection = new DatabaseConnection();
        private Point mouseOffset;
        private bool isDragging = false;
        private List<boxlivre> listeLivres = new List<boxlivre>();
        private DatebaseManager databaseManager = new DatebaseManager();
        //private boxlivre lastselected = null;
        public int large;
        public int hauteur;

        public Accueil()
        {
            large = (4 * this.Width) / 100;
            hauteur = (98 * this.Height) / 100;
            InitializeComponent();
            InitializeTimer();
            actualiser();
            encours();
            pretdomicile();
            disponible();
            parametre.regle();
            scrolbar.Height = btn_accueil.Height;
            scrolbar.Top = btn_accueil.Top;
            pretSurPlace1.BringToFront();
            gauche.Enabled = false;
            droite.Enabled = true;
            droite.BringToFront();
            gauche.BringToFront();
            voir.Visible = false;

            //adherentPage1.BringToFront();
            //page_accueil1.BringToFront();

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

        public static int parentx, parentY;
        public void actualiser()
        {
            try
            {
                parametre.regle();
                pretDomicile1.AfficherAdherent();
                pretDomicile1.EffaceDetailMembre();
                pretDomicile1.Refresh();
                livrePage1.AfficherLivres();
                livrePage1.EffaceDetailLivre();
                livrePage1.Refresh();
                pretSurPlace1.AfficherAdherent();
                pretSurPlace1.EffaceDetailMembre();
                pretSurPlace1.Refresh();
                disponible();
                encours();
                pretdomicile();
            }
            catch (Exception ex)
            {
                MessageBox.Show("dodo: \n" + ex);
            }
        }
        private void InitializeTimer()
        {
            timer1.Interval = 1000;
            timer1.Tick += new EventHandler(UpdateTime);
            timer1.Start();
        }

        private void UpdateTime(object sender, EventArgs e)
        {
            ora.Text = DateTime.Now.ToString("HH:mm:ss");
            date.Text = DateTime.Now.ToString("dd MMM yyyy");
        }

        public void diriger()
        {
            pretDomicile1.Actualiser();
            pretDomicile1.Refresh();
            livrePage1.Refresh();
            livrePage1.Actualiser();
            pretSurPlace1.Actualiser();
            pretSurPlace1.Refresh();
            scrolbar.Height = btn_accueil.Height;
            scrolbar.Top = btn_accueil.Top;
            pretSurPlace1.BringToFront();
            livrePage1.Visible = false;
            pretDomicile1.Visible = false;
            pretSurPlace1.Visible = true;
            droite.BringToFront();
            gauche.BringToFront();

            disponible();
            encours();
            pretdomicile();
        }

        private void Accueil_Load(object sender, EventArgs e)
        {
            try
            {
                parametre.regle();
                pretDomicile1.AfficherAdherent();
                pretDomicile1.EffaceDetailMembre();
                pretDomicile1.Refresh();
                livrePage1.AfficherLivres();
                livrePage1.EffaceDetailLivre();
                livrePage1.Refresh();
                pretSurPlace1.AfficherAdherent();
                pretSurPlace1.EffaceDetailMembre();
                pretSurPlace1.Refresh();
                disponible();
                encours();
                pretdomicile();
            }
            catch (Exception ex)
            {
                MessageBox.Show("dodo: \n" + ex);
            }
        }

        private void btn_accueil_Click(object sender, EventArgs e)
        {
            scrolbar.Height = btn_accueil.Height;
            scrolbar.Top = btn_accueil.Top;
            pretSurPlace1.BringToFront();
            livrePage1.Visible = false;
            pretDomicile1.Visible = false;
            pretSurPlace1.Visible = true;
            droite.BringToFront();
            gauche.BringToFront();
        }

        private void btn_ouvrage_Click(object sender, EventArgs e)
        {
            scrolbar.Height = btn_ouvrage.Height;
            scrolbar.Top = btn_ouvrage.Top;
            livrePage1.BringToFront();
            pretDomicile1.Visible = false;
            pretSurPlace1.Visible = false;
            livrePage1.Visible = true;

        }



        private void btn_deconnecter_Click(object sender, EventArgs e)
        {
            scrolbar.Height = btn_deconnecter.Height;
            scrolbar.Top = btn_deconnecter.Top;
            DialogResult result = MessageBox.Show(
                "Voulez vous vraiment déconnecter ?",
                "Deconnexion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (result == DialogResult.Yes)
            {
                Form modalBackground = new Form();
                using (sedeconnecter sedeconnecter = new sedeconnecter())
                {
                    modalBackground.StartPosition = FormStartPosition.Manual;
                    modalBackground.FormBorderStyle = FormBorderStyle.None;
                    modalBackground.Opacity = 0.3d;
                    modalBackground.BackColor = Color.Black;
                    modalBackground.Size = this.Size;
                    modalBackground.Location = this.Location;
                    modalBackground.ShowInTaskbar = false;
                    modalBackground.Show();
                    sedeconnecter.Owner = modalBackground;

                    parentx = this.Location.X;
                    parentY = this.Location.Y;
                    sedeconnecter.ShowDialog();
                    modalBackground.Dispose();
                }
            }
            else
            {
                scrolbar.Height = btn_accueil.Height;
                scrolbar.Top = btn_accueil.Top;
                pretSurPlace1.BringToFront();
                livrePage1.Visible = false;
                pretDomicile1.Visible = false;
                pretSurPlace1.Visible = true;
                droite.BringToFront();
                gauche.BringToFront();
                return;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btn_livreRetour_Click(object sender, EventArgs e)
        {
            scrolbar.Height = btn_livreRetour.Height;
            scrolbar.Top = btn_livreRetour.Top;
            retourLivre1.BringToFront();
            voir.Visible = true;
            voir.BringToFront();
        }

        public void actualise_Click(object sender, EventArgs e)
        {
            parametre.regle();
            pretDomicile1.Actualiser();
            pretDomicile1.Refresh();
            livrePage1.Refresh();
            livrePage1.Actualiser();
            pretSurPlace1.Actualiser();
            pretSurPlace1.Refresh();
            disponible();
            encours();
            pretdomicile();
            //MessageBox.Show("dure: " + Reglage.Durer + "\n exemple: " + Reglage.Exemplaire + "\n Armoire: " + Reglage.Armoire);
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void encours()
        {
            using (MySqlConnection connection = dbconnection.GetConnection())
            {
                if (connection.State == ConnectionState.Open)
                {
                    try
                    {
                        string query = "SELECT COUNT(*) FROM emprunte WHERE type_interaction LIKE '%Lecture sur place%'";


                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            object result = command.ExecuteScalar();
                            Encours.Text = result != null ? result.ToString() : "0";
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur d'affichage:" + ex.Message);
                    }
                }

            }
        }

        private void pretdomicile()
        {
            using (MySqlConnection connection = dbconnection.GetConnection())
            {

                if (connection.State == ConnectionState.Open)
                {
                    try
                    {
                        string query = "SELECT COUNT(*) FROM emprunte WHERE type_interaction LIKE '%Prêt à domicile%'";

                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            object result = command.ExecuteScalar();
                            pret.Text = result != null ? result.ToString() : "0";
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur d'affichage:" + ex.Message);
                    }
                }


            }
        }

        private void disponible()
        {
            using (MySqlConnection connection = dbconnection.GetConnection())
            {
                if (connection.State == ConnectionState.Open)
                {
                    try
                    {
                        string query = "SELECT COUNT(*)  FROM adherent A JOIN emprunte E ON A.numAdherent = E.numAdherent WHERE E.dateRetour < CURDATE() AND E.Type_interaction LIKE '%Prêt à domicile%'";


                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            object result = command.ExecuteScalar();
                            dispo.Text = result != null ? result.ToString() : "0";
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur d'affichage:" + ex.Message);
                    }
                }
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form modalBackground = new Form();
            using (FacebookM facebook = new FacebookM())
            {
                modalBackground.StartPosition = FormStartPosition.Manual;
                modalBackground.FormBorderStyle = FormBorderStyle.None;
                modalBackground.Opacity = 0.3d;
                modalBackground.BackColor = Color.Black;
                modalBackground.Size = this.Size;
                modalBackground.Location = this.Location;
                modalBackground.ShowInTaskbar = false;
                modalBackground.Show();
                facebook.Owner = modalBackground;

                parentx = this.Location.X;
                parentY = this.Location.Y;
                facebook.ShowDialog();
                modalBackground.Dispose();

            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form modalBackground = new Form();
            using (whatsapp what = new whatsapp())
            {
                modalBackground.StartPosition = FormStartPosition.Manual;
                modalBackground.FormBorderStyle = FormBorderStyle.None;
                modalBackground.Opacity = 0.3d;
                modalBackground.BackColor = Color.Black;
                modalBackground.Size = this.Size;
                modalBackground.Location = this.Location;
                modalBackground.ShowInTaskbar = false;
                modalBackground.Show();
                what.Owner = modalBackground;

                parentx = this.Location.X;
                parentY = this.Location.Y;
                what.ShowDialog();
                modalBackground.Dispose();

            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form modalBackground = new Form();
            using (parametre reglage = new parametre())
            {
                modalBackground.StartPosition = FormStartPosition.Manual;
                modalBackground.FormBorderStyle = FormBorderStyle.None;
                modalBackground.Opacity = 0.3d;
                modalBackground.BackColor = Color.Black;
                modalBackground.Size = this.Size;
                modalBackground.Location = this.Location;
                modalBackground.ShowInTaskbar = false;
                modalBackground.Show();
                reglage.Owner = modalBackground;

                parentx = this.Location.X;
                parentY = this.Location.Y;
                reglage.ShowDialog();
                modalBackground.Dispose();

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pretDomicile1.BringToFront();
            pretDomicile1.Visible = true;
            gauche.Enabled = true;
            droite.Enabled = false;
            gauche.BringToFront();
            droite.BringToFront();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            pretSurPlace1.BringToFront();
            pretSurPlace1.Visible = true;
            gauche.Enabled = false;
            droite.Enabled = true;
            droite.BringToFront();
            gauche.BringToFront();
        }

        private void voir_Click(object sender, EventArgs e)
        {
            pretDomicile1.BringToFront();
            pretDomicile1.Visible = true;
            scrolbar.Height = btn_accueil.Height;
            scrolbar.Top = btn_accueil.Top;
            gauche.Enabled = true;
            droite.Enabled = false;
            gauche.BringToFront();
            droite.BringToFront();
            voir.Visible = false;
        }
    }
}
