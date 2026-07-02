using GestionBibliotheque.Adherents;
using Google.Protobuf.WellKnownTypes;
using MySql.Data.MySqlClient;
//using ServiceStack;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionBibliotheque.Emprunte
{
    public partial class RetourLivre : UserControl
    {
        private DatabaseConnection dbconnection = new DatabaseConnection();
        public RetourLivre()
        {
            InitializeComponent();
            NumRecupere.TextChanged += NumRecupere_TextChanged;
            NumRecupere.KeyPress += NumRecupere_KeyPress;

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void RetourLivre_Load(object sender, EventArgs e)
        {

        }

        static bool veriierformat(string id)
        {
            string valid = @"^M\d{4}-L\d{4}$";
            return Regex.IsMatch(id, valid);
        }

        private void btn_reserver_Click(object sender, EventArgs e)
        {
            string Numero = NumRecupere.Text;
            string numAdherent = "";
            string CodeLivre = "";
            if (Numero == "")
            {
                MessageBox.Show("Veuillez  saisir le numero de récuperation...", "champs vide", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (veriierformat(Numero))
            {
                string[] part = Numero.Split('-');
                numAdherent = part[0];
                CodeLivre = part[1];
            }
            else
            {
                MessageBox.Show("Le numéro de récupération saisi ne respecte pas le format requis!", "Numéro invalide", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            string HeureRetour = DateTime.Now.ToString("HH:mm:ss");
            //bool valide = false;


            try
            {
                using (MySqlConnection connection = dbconnection.GetConnection())
                {
                    if (connection.State == ConnectionState.Open)
                    {
                        string select = "SELECT COUNT(*) As isa, HeureRetour FROM emprunte WHERE numRecuperation = @code";
                        using (MySqlCommand command = new MySqlCommand(select, connection))
                        {
                            command.Parameters.AddWithValue("@code", Numero);
                            using (MySqlDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    int count = Convert.ToInt32(reader["isa"]);
                                    object heur = reader["HeureRetour"];
                                    //dateRetour
                                    //object date = reader["dateRetour"];
                                    //DateTime dateretour = Convert.ToDateTime(date);
                                    //DateTime now = DateTime.Now;
                                    if (count == 0)
                                    {
                                        MessageBox.Show("Nous ne pouvons pas trouver vos numéro,Verifier bien votre numéro", "Numéro introuvable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        return;
                                    }
                                    else if (heur != DBNull.Value)
                                    {
                                        MessageBox.Show("Vous avez déjà retourné ce livre", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                        return;
                                    }
                                    //else if(now < dateretour)
                                    //{
                                    //    MessageBox.Show("Vous ne pouvez pas rendre ce livre avant le " + dateretour.ToString("dd MMM yyyy"), "Attention", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                    //    return;
                                    //}
                                }

                            }
                        }


                        string ouvre = "UPDATE ouvrage SET NbrCopie = NbrCopie + 1 WHERE CodeLivre = @kody";
                        using (MySqlCommand cmd = new MySqlCommand(ouvre, connection))
                        {
                            cmd.Parameters.AddWithValue("@kody", CodeLivre);
                            cmd.ExecuteNonQuery();
                        }

                        //Mettre à jour la table emprunte en les ID récupérées
                        string queryUpdate = "UPDATE emprunte SET HeureRetour = @HeureRetour WHERE numAdherent = @numAdherent AND CodeLivre = @CodeLivre";
                        using (MySqlCommand command = new MySqlCommand(queryUpdate, connection))
                        {
                            command.Parameters.AddWithValue("@numAdherent", numAdherent);
                            command.Parameters.AddWithValue("@CodeLivre", CodeLivre);
                            command.Parameters.AddWithValue("@HeureRetour", HeureRetour);
                            int verifier = command.ExecuteNonQuery();
                            if (verifier > 0)
                            {
                                MessageBox.Show("Merci d'avoir rendre le Livre à temps!", "Accès Terminé", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                NumRecupere.Clear();
                            }
                            else
                            {
                                MessageBox.Show("Une problème survenue lors de recuperation de vos Numero, Verifier bien vos numero de récuperation! ", "Numero introuvable", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible de récupérer vos numéro, Veuillez attendre quelques Secondes ! \n \n" + ex, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_affiche_reservation_Click(object sender, EventArgs e)
        {
            //EmprunteForm emprunteForm = new EmprunteForm();
            //emprunteForm.ShowDialog();

        }

        private void NumRecupere_TextChanged(object sender, EventArgs e)
        {
            string kody = NumRecupere.Text;
            NumRecupere.ForeColor = Color.Black;
            if (kody.Length > 0 && kody[0] != 'M')
            {
                NumRecupere.ForeColor = Color.Red;
            }
            else if (kody.Length > 1 && kody.Length <= 5 && !char.IsDigit(kody[kody.Length - 1]))
            {
                NumRecupere.ForeColor = Color.Red;
            }
            else if (kody.Length > 5 && kody[5] != '-')
            {
                NumRecupere.ForeColor = Color.Red;
            }
            else if (kody.Length > 6 && kody[6] != 'L')
            {
                NumRecupere.ForeColor = Color.Red;
            }
            else if (kody.Length > 7 && kody.Length <= 11 && !char.IsDigit(kody[kody.Length - 1]))
            {
                NumRecupere.ForeColor = Color.Red;
            }
            else
            {
                NumRecupere.ForeColor = Color.Black;
                
            }
        }

        private void NumRecupere_KeyPress(object sender, KeyPressEventArgs e)
        {
            int taille = 11;
            string kody = NumRecupere.Text;
            if (kody.Length >= taille && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

    }
}
