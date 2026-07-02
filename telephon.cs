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
    public partial class telephon : Form
    {
        public telephon()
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
            e.Graphics.DrawPath(new Pen(Color.FromArgb(191, 115, 48), 3), path);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
