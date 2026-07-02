namespace GestionBibliotheque
{
    public partial class Chargement : Form
    {
        public Chargement()
        {
            InitializeComponent();
        }
        private void Timer1_Tick_1(object sender, EventArgs e)
        {
            panel2.Width += 6;
            if (panel2.Width > 268)
            {
                timer1.Stop();
                seconnecter login = new();
                login.Show();
                this.Hide();
            }
        }
    }
}
