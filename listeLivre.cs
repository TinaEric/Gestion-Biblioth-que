using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionBibliotheque
{
    public partial class listeLivre : UserControl
    {
        private DatabaseConnection dbconnection;
        public listeLivre()
        {
            InitializeComponent();
            initializeListeview();
            dbconnection = new DatabaseConnection();
        }

        private void listeLivre_Load(object sender, EventArgs e)
        {
            try
            {
                LoadLivre();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void initializeListeview()
        {
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;

            listView1.Columns.Add("Livre existant", 150, HorizontalAlignment.Left);
            ImageList image = new ImageList();
            image.Images.Add(Image.FromFile("D:\\Project C-sharp\\Icone\\star.png"));
            listView1.SmallImageList = image;
        }

        private void LoadLivre()
        {
            string query = "SELECT Titre FROM ouvrage";
            using (MySqlConnection connection = dbconnection.GetConnection())
            {
                MySqlCommand command = new MySqlCommand(query, connection);
                //connection.Open();
                MySqlDataReader reader = command.ExecuteReader();
                listView1.Items.Clear();
                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem();
                    listView1.Items.Add(item);
                }
                reader.Close();
            }
        }

        private void btn_commencer_adherent_Click(object sender, EventArgs e)
        {
            ////scrolbar.Height = btn_ouvrage.Height;
            ////scrolbar.Top = btn_ouvrage.Top;
            ////ouvrage2.BringToFront();
            //ouvrage ouvrage = new ouvrage();
            //ouvrage.Show();
        }
    }
}
