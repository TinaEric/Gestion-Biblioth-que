using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace GestionBibliotheque.composant
{
    public partial class border : UserControl
    {

        public border()
        {
            InitializeComponent();
            
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            //base.OnPaint(e);
            //using (Pen bordure = new Pen(Color.Black, 2))
            //{
            //    g.DrawRectangle(bordure, 0, 0, this.Width - 1, this.Height - 1);
            //}


            base.OnPaint(e);
            //Graphics g = e.Graphics;
            //using (SolidBrush shadow = new SolidBrush(Color.White))
            //{
            //    g.FillRectangle(shadow, new Rectangle(5, 5, this.Width - 5, this.Height - 5));
            //}
            GraphicsPath path = new GraphicsPath();
            int raduis = 15;
            Rectangle rect = new Rectangle(0, 0, this.Width, this.Height);
            path.AddArc(rect.X, rect.Y, raduis, raduis, 180, 90);
            path.AddArc(rect.Right - raduis, rect.Y, raduis, raduis, 270, 90);
            path.AddArc(rect.Right - raduis, rect.Bottom - raduis, raduis, raduis, 0, 90);
            path.AddArc(rect.X, rect.Bottom - raduis, raduis, raduis, 90, 90);
            path.CloseFigure();

            this.Region = new Region(path);
            e.Graphics.DrawPath(new Pen(this.BackColor, 3), path);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
