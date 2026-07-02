using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionBibliotheque.composant
{
    public partial class infoLivre : UserControl
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Titre {  set => titre_livre_info.Text = value; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Auteur { set => Auteur_livre_info.Text = value; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string DatePublication { set => datePub_livre_info.Text = value; }
        public infoLivre()
        {
            InitializeComponent();
            underLine = new Panel
            {
                Size = new Size(170,1),
                BackColor = Color.FromArgb(191, 115, 48),
                Visible = false,
                Location = new Point(138, 467),
            };
        }

        private void btn_supp_info_MouseEnter(object sender, EventArgs e)
        {
            btn_supp_info.ForeColor = System.Drawing.Color.White;
            btn_supp_info.BackColor = System.Drawing.Color.Red;
            btn_supp_info.FlatAppearance.BorderSize = 0;
        }

        private void btn_supp_info_MouseLeave(object sender, EventArgs e)
        {
            btn_supp_info.ForeColor = System.Drawing.Color.FromArgb(191, 115, 48);
            btn_supp_info.BackColor = System.Drawing.Color.Transparent;
            btn_supp_info.FlatAppearance.BorderSize = 2;
            btn_supp_info.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(191, 115, 48);
        }

        private void btn_modifier_info_MouseEnter(object sender, EventArgs e)
        {
            btn_modifier_info.ForeColor = System.Drawing.Color.White;
            btn_modifier_info.BackColor = System.Drawing.Color.FromArgb(191, 115, 48);
            btn_modifier_info.FlatAppearance.BorderSize = 0;
        }

        private void btn_modifier_info_MouseLeave(object sender, EventArgs e)
        {

            btn_modifier_info.ForeColor = System.Drawing.Color.FromArgb(191, 115, 48);
            btn_modifier_info.BackColor = System.Drawing.Color.Transparent;
            btn_modifier_info.FlatAppearance.BorderSize = 2;
            btn_modifier_info.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(191, 115, 48);

        }

        private void image_livre_info_Click(object sender, EventArgs e)
        {

        }

        private void btn_modifier_info_Click(object sender, EventArgs e)
        {

        }

        private void btn_supp_info_Click(object sender, EventArgs e)
        {

        }

        private void add_livre_info_MouseEnter(object sender, EventArgs e)
        {
            underLine.Visible = true;
      
        }

        private void add_livre_info_MouseLeave(object sender, EventArgs e)
        {
            underLine.Visible = false;
        }

        private void add_livre_info_Click(object sender, EventArgs e)
        {
            Form ombre = new Form();
            ombre.FormBorderStyle = FormBorderStyle.None;
            ombre.BackColor = Color.Black;
            ombre.Opacity = 0.3f;
            ombre.ShowInTaskbar = false;
            ombre.Size = new Size(400, 300);
            ombre.Location = new Point(200, 150);
                //ito ambany ito
            fenetreAjouteLivre ajout = new fenetreAjouteLivre();
            ajout.Show();

        }
    }
}
