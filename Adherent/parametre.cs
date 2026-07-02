using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionBibliotheque.Adherent
{
    public partial class parametre : Form
    {
        
        public static class Reglage
        {
            public static int Durer { get; set; }
            public static int Exemplaire { get; set; }
            public static int Armoire { get; set; }
        }
        public parametre()
        {
            InitializeComponent();
            regle();
        }

        private void parametre_timer_Tick(object sender, EventArgs e)
        {
            if (Opacity >= 1)
            {
                parametre_timer.Stop();
            }
            else
            {
                Opacity += .03;
            }
            int y = Accueil.parentY += 3;
            this.Location = new Point(Accueil.parentx + 330, y);
            if (y >= i)
            {
                parametre_timer.Stop();
            }
        }
        int i;
        private void parametre_Load(object sender, EventArgs e)
        {
            i = Accueil.parentY + 145;
            this.Location = new Point(Accueil.parentx + 330, Accueil.parentY + 145);
            Reglage.Durer = Properties.Settings.Default.Durer;
            Reglage.Exemplaire = Properties.Settings.Default.Exemplaire;
            Reglage.Armoire = Properties.Settings.Default.Armoire;
        }
        public static void regle()
        {
            Reglage.Durer = Properties.Settings.Default.Durer;
            Reglage.Exemplaire = Properties.Settings.Default.Exemplaire;
            Reglage.Armoire = Properties.Settings.Default.Armoire;
        }
        private void quite_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void minimise_btn_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btn_applique_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.Durer = (int)dureE.Value;
            Properties.Settings.Default.Exemplaire = (int)nbrexemple.Value;
            Properties.Settings.Default.Armoire = (int)nbrArrmoire.Value;
            Properties.Settings.Default.Save();
            btn_applique.Enabled = false;
        }
    }
}
