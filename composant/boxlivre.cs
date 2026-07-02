using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace GestionBibliotheque.composant
{
    public partial class boxlivre : UserControl
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Livre LivreData { get; set; }
        public event EventHandler ControleClique;
        public event Action<Livre> livreselected;
        public bool clique = false;
        //private boxlivre lastselected = null;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Titre { set => titreLabel.Text = value;  }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string TitreCaher { set; get; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Auteur { set => auteurLabel.Text = value; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string DatePublication { set => dateLabel.Text = value; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Categorie { set; get; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string statut { set; get; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int nbrCopie { set; get; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ImageLivre
        {
            set
            {
              
                    if (verification(value))
                    {
                        photoLabel.Image = Image.FromFile(value);
                    }
                    else
                    {
                        photoLabel.Image = Image.FromFile("D:\\Project C-sharp\\Icone\\pardefaut.png");
                    } 
            }
        }
        public boxlivre(Livre boki)
        {
            InitializeComponent();
            this.LivreData = boki ?? throw new ArgumentNullException(nameof(boki));
            titreLabel.Text = boki.Titre;
            auteurLabel.Text = boki.Auteur;
            dateLabel.Text = boki.DatePublication.ToString("dd MMM yyyy");
            if (boki.Statut == "Occupé") stat.Image = Image.FromFile("D:\\Project C-sharp\\Icone\\traverser (1).png");


            scrol = new Panel
            {
                Size = new Size(3, this.Height),
                BackColor = Color.FromArgb(191, 115, 48),
                Visible = false,
                Location = new Point(0, 0),
            };
            scrol1 = new Panel
            {
                Size = new Size(3, this.Height),
                BackColor = Color.FromArgb(191, 115, 48),
                Visible = false,
                Location = new Point(327, 0),
            };
            this.Controls.Add(scrol);
            this.Controls.Add(scrol1);
            this.MouseEnter += Boxlivre_MouseEnter;
            this.MouseLeave += Boxlivre_MouseLeave;
            this.Click += Boxlivre_Click;
        }
        public bool verification(string chemin)
        {
            try
            {
                return File.Exists(chemin);
            }
            catch(Exception ex)
            {
                MessageBox.Show("N'existe pas!!!!");
                return false;
            }
        }

        private void Boxlivre_Click(object? sender, EventArgs e)
        {
            if (clique == false)
            {
                this.BackColor = Color.FromArgb(191, 115, 48);
                panel2.BackColor = Color.FromArgb(191, 115, 48);
                panel1.BackColor = Color.FromArgb(191, 115, 48);
                pictureBox2.BackColor = Color.FromArgb(191, 115, 48);
                pictureBox2.Image = Image.FromFile("D:\\Project C-sharp\\Icone\\VraiBlanc.png");
                titreLabel.ForeColor = Color.White;
                auteurLabel.ForeColor = Color.Gainsboro;
                dateLabel.ForeColor = Color.Gainsboro;
                clique = true;
            }
            else
            {
                this.BackColor = Color.FromArgb(250, 250, 250);
                panel2.BackColor = Color.FromArgb(250, 250, 250);
                panel1.BackColor = Color.FromArgb(250, 250, 250);
                pictureBox2.BackColor = Color.FromArgb(250, 250, 250);
                pictureBox2.Image = Image.FromFile("D:\\Project C-sharp\\Icone\\VraiNoir.png");
                titreLabel.ForeColor = Color.Black;
                auteurLabel.ForeColor = Color.Gray;
                dateLabel.ForeColor = Color.Gray;
                clique = false;
            }
            //ControleClique?.Invoke(this, EventArgs.Empty);
            livreselected?.Invoke(this.LivreData);
        }

        private void Boxlivre_MouseLeave(object? sender, EventArgs e)
        {
            scrol.Visible = false;
            scrol1.Visible = false;
        }

        private void Boxlivre_MouseEnter(object? sender, EventArgs e)
        {
            scrol.Visible = true;
            scrol1.Visible = true;
            scrol1.BringToFront();
            scrol.BringToFront();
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

        private void boxlivre_Load(object sender, EventArgs e)
        {
            //if (this.BackColor == Color.FromArgb(191, 115, 48))
            //{
            //    panel2.BackColor = Color.FromArgb(191, 115, 48);
            //    panel1.BackColor = Color.FromArgb(191, 115, 48);
            //    pictureBox2.BackColor = Color.FromArgb(191, 115, 48);
            //    pictureBox2.Image = Image.FromFile("D:\\Project C-sharp\\Icone\\VraiBlanc.png");
            //    titreLabel.ForeColor = Color.White;
            //    auteurLabel.ForeColor = Color.Gainsboro;
            //    dateLabel.ForeColor = Color.Gainsboro;
            //}
            //else
            //{
            //    panel2.BackColor = Color.White;
            //    panel1.BackColor = Color.White;
            //    pictureBox2.BackColor = Color.White;
            //    pictureBox2.Image = Image.FromFile("D:\\Project C-sharp\\Icone\\VraiNoir.png");
            //    titreLabel.ForeColor = Color.Black;
            //    auteurLabel.ForeColor = Color.Gray;
            //    dateLabel.ForeColor = Color.Gray;
            //}
        }
    }
}
