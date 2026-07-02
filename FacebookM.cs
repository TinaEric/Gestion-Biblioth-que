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

namespace GestionBibliotheque
{
    public partial class FacebookM : Form
    {
        public FacebookM()
        {
            InitializeComponent();
        }
        protected override void OnPaint(PaintEventArgs e)
        {

            base.OnPaint(e);
            GraphicsPath path = new GraphicsPath();
            int raduis = 15;
            Rectangle rect = new Rectangle(0, 0, this.Width, this.Height);
            path.AddArc(rect.X, rect.Y, raduis, raduis, 180, 90);
            path.AddArc(rect.Right - raduis, rect.Y, raduis, raduis, 270, 90);
            path.AddArc(rect.Right - raduis, rect.Bottom - raduis, raduis, raduis, 0, 90);
            path.AddArc(rect.X, rect.Bottom - raduis, raduis, raduis, 90, 90);
            path.CloseFigure();

            this.Region = new Region(path);
            e.Graphics.DrawPath(new Pen(Color.White, 3), path);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        int i;
        private void facebook_timer_Tick(object sender, EventArgs e)
        {
            if (Opacity >= 1)
            {
                facebook_timer.Stop();
            }
            else
            {
                Opacity += .03;
            }
            int y = Accueil.parentY += 3;
            this.Location = new Point(Accueil.parentx + 328, y);
            if (y >= i)
            {
                facebook_timer.Stop();
            }
        }

        private void FacebookM_Load(object sender, EventArgs e)
        {
            i = Accueil.parentY + 200;
            this.Location = new Point(Accueil.parentx + 328, Accueil.parentY + 200);
        }
    }
}
