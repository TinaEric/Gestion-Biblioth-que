using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using MySql.Data;
using System.Collections;
using System.Linq.Expressions;
using MySqlX.XDevAPI.Common;

namespace GestionBibliotheque
{
    public partial class page_accueil : UserControl
    {
        private DatabaseConnection dbconnection;
        public page_accueil()
        {
            InitializeComponent();
            dbconnection = new DatabaseConnection();

            panelDisponible.Click += (s, e) => MettreAjourLabelDisponible();
            panelOccupe.Click += (s, e) => MettreAjourLabelOccupe();
            panelLecturePlace.Click += (s, e) => MettreAjourLabelLecturePlace();
            panelLectureDomicile.Click += (s, e) => MettreAjourLabelLectureDomicile();
            panelAdherentTravailleur.Click += (s, e) => MettreAjourLabelAdherentTravailleur();
            panelAdherentEtudiants.Click += (s, e) => MettreAjourLabelAdherentEtudiants();

            labelAdhrentEtudiants.Visible = true;

        }
        private void MettreAjourLabelDisponible()
        {
            using (MySqlConnection connection = dbconnection.GetConnection())
            {
                if (connection.State == ConnectionState.Open)
                {
                    try
                    {
                        string query = "SELECT COUNT(*)FROM ouvrage WHERE statut = 'libre'";

                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            object result = command.ExecuteScalar();
                            labelDisponible.Text = result != null ? result.ToString() : "0";
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur d'affichage:" + ex.Message);
                    }
                }
            }
        }
        private void MettreAjourLabelOccupe()
        {
            using (MySqlConnection connection = dbconnection.GetConnection())
            {
                if (connection.State == ConnectionState.Open)
                {
                    try
                    {
                        string query = "SELECT COUNT(*)FROM ouvrage WHERE statut = 'Occupé'";

                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            object result = command.ExecuteScalar();
                            labelOccupe.Text = result != null ? result.ToString() : "0";
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur d'affichage:" + ex.Message);
                    }
                }
            }
        }

        private void MettreAjourLabelLecturePlace()
        {
            using (MySqlConnection connection = dbconnection.GetConnection())
            {
                if (connection.State == ConnectionState.Open)
                {
                    try
                    {
                        string query = "SELECT COUNT(*)FROM emprunte WHERE type_interaction = 'Lecture sur place'";


                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            object result = command.ExecuteScalar();
                            labelLecturePlace.Text = result != null ? result.ToString() : "0";
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur d'affichage:" + ex.Message);
                    }
                }

            }
        }
        private void MettreAjourLabelLectureDomicile()
        {
            using (MySqlConnection connection = dbconnection.GetConnection())
            {

                if (connection.State == ConnectionState.Open)
                {
                    try
                    {
                        string query = "SELECT COUNT(*)FROM emprunte WHERE type_interaction = 'Prêt à domicile'";

                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            object result = command.ExecuteScalar();
                            labelLectureDomicile.Text = result != null ? result.ToString() : "0";
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur d'affichage:" + ex.Message);
                    }
                }


            }
        }
        private void MettreAjourLabelAdherentTravailleur()
        {
            using (MySqlConnection connection = dbconnection.GetConnection())
            {
                if (connection.State == ConnectionState.Open)
                {
                    try
                    {
                        string query = "SELECT COUNT(*)FROM adherent ";

                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            object result = command.ExecuteScalar();
                            labelAherentTravailleur.Text = result != null ? result.ToString() : "0";
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Echec d'affichage:" + ex.Message);
                    }
                }

            }
        }
        private void MettreAjourLabelAdherentEtudiants()
        {
            using (MySqlConnection connection = dbconnection.GetConnection())
            {
                if (connection.State == ConnectionState.Open)
                {
                    try
                    {
                        string query = "SELECT COUNT(*)FROM adherent ";

                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            object result = command.ExecuteScalar();
                            labelAdhrentEtudiants.Text = result != null ? result.ToString() : "0";
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Echec d'affichage de nombre d'adhérent étudiant:" + ex, "Grand Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void panelAdherentEtudiants_Paint(object sender, PaintEventArgs e)
        {

        }

        private void page_accueil_Load(object sender, EventArgs e)
        {
            MettreAjourLabelAdherentEtudiants();
            MettreAjourLabelAdherentTravailleur();
            MettreAjourLabelDisponible();
            MettreAjourLabelOccupe();
            MettreAjourLabelLectureDomicile();
            MettreAjourLabelLecturePlace();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MettreAjourLabelAdherentEtudiants();
            MettreAjourLabelAdherentTravailleur();
            MettreAjourLabelDisponible();
            MettreAjourLabelOccupe();
            MettreAjourLabelLectureDomicile();
            MettreAjourLabelLecturePlace();

        }
    }

}
