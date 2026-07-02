using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace GestionBibliotheque.Adherents
{
    public partial class boxAdherent : UserControl
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Membre MembreData { get; set; }
        public event EventHandler ControleClique;
        public event Action<Membre> Membreselected;
        public bool clique = false;
        private Membre membre;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string NomAdherent { set => nomLabel.Text = value; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Email { set => emailLabel.Text = value; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]


        public string Adresse { set; get; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Telephone { set; get; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Metier { set => numero.Text = value; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Activity { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string IDMembre { set => ID_Membre.Text = value; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string NomAdherentCacher { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime DateRetour { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Etat { get; set; }


        public boxAdherent(Membre mpikambana)
        {
            InitializeComponent();
            this.MembreData = mpikambana ?? throw new ArgumentNullException(nameof(mpikambana));
            nomLabel.Text = mpikambana.NomAdherent;
            emailLabel.Text = mpikambana.Email;
            numero.Text = mpikambana.Telephone;
            ID_Membre.Text = mpikambana.NumRecuperation;
            if (mpikambana.Action == "Lecture sur place")
            {
                intere.Image = Image.FromFile("D:\\Project C-sharp\\Icone\\livraison-24h-24.png");
            }
            else
            {
                intere.Image = Image.FromFile("D:\\Project C-sharp\\Icone\\termine.png");

            }

            scrol = new Panel
            {
                Size = new Size(3, this.Height),
                BackColor = Color.FromArgb(191, 115, 48),
                Visible = false,
                Location = new Point(0, 0),
            };
            scrol2 = new Panel
            {
                Size = new Size(3, this.Height),
                BackColor = Color.FromArgb(191, 115, 48),
                Visible = false,
                Location = new Point(327, 0),
            };
            this.Controls.Add(scrol);
            this.Controls.Add(scrol2);
            this.MouseEnter += BoxAdherent_MouseEnter;
            this.MouseLeave += BoxAdherent_MouseLeave;
            this.Click += BoxAdherent_Click;
        }


        public bool verification(string chemin)
        {
            try
            {
                return File.Exists(chemin);
            }
            catch (Exception ex)
            {
                MessageBox.Show("N'existe pas!!!!");
                return false;
            }
        }

        private void BoxAdherent_Click(object? sender, EventArgs e)
        {
            if (clique == false)
            {
                this.BackColor = Color.FromArgb(191, 115, 48);
                panel2.BackColor = Color.FromArgb(191, 115, 48);
                panel1.BackColor = Color.FromArgb(191, 115, 48);
                pictureBox2.BackColor = Color.FromArgb(191, 115, 48);
                pictureBox2.Image = Image.FromFile("D:\\Project C-sharp\\Icone\\VraiBlanc.png");
                nomLabel.ForeColor = Color.White;
                emailLabel.ForeColor = Color.Gainsboro;
                numero.ForeColor = Color.Gainsboro;
                ID_Membre.ForeColor = Color.Gainsboro;
                clique = true;
            }
            else
            {
                this.BackColor = Color.FromArgb(250,250,250);
                panel2.BackColor = Color.FromArgb(250, 250, 250);
                panel1.BackColor = Color.FromArgb(250, 250, 250);
                pictureBox2.BackColor = Color.FromArgb(250, 250, 250);
                pictureBox2.Image = Image.FromFile("D:\\Project C-sharp\\Icone\\VraiNoir.png");
                nomLabel.ForeColor = Color.Black;
                emailLabel.ForeColor = Color.Gray;
                numero.ForeColor = Color.Gray;
                ID_Membre.ForeColor = Color.Gray;
                clique = false;

            }
            //ControleClique?.Invoke(this, EventArgs.Empty);
            Membreselected?.Invoke(this.MembreData);
        }


        private void BoxAdherent_MouseLeave(object? sender, EventArgs e)
        {
            scrol.Visible = false;
            scrol2.Visible = false;
        }

        private void BoxAdherent_MouseEnter(object? sender, EventArgs e)
        {
            scrol.Visible = true;
            scrol2.Visible = true;
            scrol.BringToFront();
            scrol2.BringToFront();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            GraphicsPath path = new GraphicsPath();
            int raduis = 10;
            Rectangle rect = new Rectangle(0, 0, this.Width, this.Height);
            path.AddArc(rect.X, rect.Y, raduis, raduis, 180, 90);
            path.AddArc(rect.Right - raduis, rect.Y, raduis, raduis, 270, 90);
            path.AddArc(rect.Right - raduis, rect.Bottom - raduis, raduis, raduis, 0, 90);
            path.AddArc(rect.X, rect.Bottom - raduis, raduis, raduis, 90, 90);
            path.CloseFigure();

            this.Region = new Region(path);
            e.Graphics.DrawPath(new Pen(Color.Gray, 2), path);


        }

        private void boxAdherent_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
