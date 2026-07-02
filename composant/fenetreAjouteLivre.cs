using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
//using System.Runtime.InteropServices;
using System.Drawing.Printing;

namespace GestionBibliotheque.composant
{
    public partial class fenetreAjouteLivre : Form
    {
        
        
        public fenetreAjouteLivre()
        {
            InitializeComponent();
            //Margins margins = new Margins { Left = -1,Right = -1,Top = -1,Bottom = -1};

            //DwmExtendFrameIntroClientArea(this.Handle, ref margins);
        }
        //private static extern int DwmExtendFrameIntroClientArea(IntPtr hwnd, ref Margins pMargins);
        //struct Margins
        //{
        //    public int Left, Right, Top, Bottom;
        //}
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btn_ajout_livre_MouseEnter(object sender, EventArgs e)
        {
            btn_ajout_livre.ForeColor = System.Drawing.Color.White;
            btn_ajout_livre.BackColor = System.Drawing.Color.FromArgb(191, 115, 48);
            btn_ajout_livre.FlatAppearance.BorderSize = 0;
        }

        private void btn_ajout_livre_MouseLeave(object sender, EventArgs e)
        {
            btn_ajout_livre.ForeColor = System.Drawing.Color.FromArgb(191, 115, 48);
            btn_ajout_livre.BackColor = System.Drawing.Color.Transparent;
            btn_ajout_livre.FlatAppearance.BorderSize = 2;
            btn_ajout_livre.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(191, 115, 48);

        }

        private void Btn_annuler_livre_MouseEnter(object sender, EventArgs e)
        {
            Btn_annuler_livre.ForeColor = System.Drawing.Color.White;
            Btn_annuler_livre.BackColor = System.Drawing.Color.FromArgb(191, 115, 48);
            Btn_annuler_livre.FlatAppearance.BorderSize = 0;
        }

        private void Btn_annuler_livre_MouseLeave(object sender, EventArgs e)
        {
            Btn_annuler_livre.ForeColor = System.Drawing.Color.FromArgb(191, 115, 48);
            Btn_annuler_livre.BackColor = System.Drawing.Color.Transparent;
            Btn_annuler_livre.FlatAppearance.BorderSize = 2;
            Btn_annuler_livre.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(191, 115, 48);

        }

        private void btn_ajout_livre_Click(object sender, EventArgs e)
        {

        }

        private void Btn_annuler_livre_Click(object sender, EventArgs e)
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

        private void fenetreAjouteLivre_Load(object sender, EventArgs e)
        {
            this.Opacity = 0;
            timer1 = new();
            timer1.Interval = 10;
            timer1.Tick += (s, e) =>
            {
                if (this.Opacity < 1) this.Opacity += 0.05;
                else timer1.Stop();
            };
            timer1.Start();

        }
    }
}
