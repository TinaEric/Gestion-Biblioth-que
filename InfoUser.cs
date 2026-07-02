using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionBibliotheque
{

    public partial class InfoUser : Form
    {
        private Point mouseOffset;
        private bool isDragging = false;
        public static class droitUser
        {
            public static string roleUser { get; set; }
        }
        public InfoUser(string nom, string email, string role)
        {
            InitializeComponent();
            Nom_info.Text = $" :   {nom}";
            email_info.Text = $" :   {email}";
            role_info.Text = $" :   Droit {role}";
            droitUser.roleUser = role;
           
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

        private void button1_Click(object sender, EventArgs e)
        {
            Accueil accueil = new Accueil();
            accueil.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btn_sinscrire_Click(object sender, EventArgs e)
        {
            seconnecter login = new();
            login.Show();
            this.Hide();
        }

        private void quite_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void minimise_btn_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void email_info_Click(object sender, EventArgs e)
        {

        }
    }
}
