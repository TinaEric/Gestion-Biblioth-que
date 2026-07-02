using GestionBibliotheque.Adherent;
//using ServiceStack.OrmLite;
using GestionBibliotheque.Adherents;
using MySql.Data;
using MySql.Data.MySqlClient;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
//using ServiceStack;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static GestionBibliotheque.Adherent.parametre;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace GestionBibliotheque.Emprunte
{
    public partial class EmprunteForm : Form
    {
        DatabaseConnection dbconnection = new DatabaseConnection();
        string Id_Livre;
        string Id_Membre;
        public EmprunteForm(string code, string titre, string auteur, DateTime datePub, string imageLivre)
        {
            InitializeComponent();
            Id_Livre = code;
            Id_Membre = DernierMembre();
            ID_Emprunte.Text = Id_Membre + "-" + Id_Livre;
            titre_affiche.Text = titre;
            auteur_affiche.Text = auteur;
            dateP.Text = datePub.ToString("dd MMM yyyy");
            image_affiche.Image = File.Exists(imageLivre) ? Image.FromFile(imageLivre) : Image.FromFile("D:\\Project C-sharp\\Icone\\pardefaut.png");
            typeInteraction.Items.AddRange(new string[] { "", "Lecture sur place", "Prêt à domicile" });
            typeInteraction.SelectedIndex = 0;
            heureDebut.Text = DateTime.Now.ToString("HH:mm");
            dateDebut.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        public string DernierMembre()
        {
            string id = "M0000";
            try
            {
                using (MySqlConnection connection = dbconnection.GetConnection())
                {
                    if (connection.State == ConnectionState.Open)
                    {
                        string query = "SELECT numAdherent FROM adherent ORDER BY numAdherent DESC LIMIT 1 ";
                        using (MySqlCommand cmd = new MySqlCommand(query, connection))
                        {
                            object result = cmd.ExecuteScalar();
                            if (result != null)
                            {
                                id = result.ToString();
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout de l'adherent:" + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Match match = Regex.Match(id, @"\d+");
            int number = match.Success ? int.Parse(match.Value) + 1 : 1;
            string numAdherent = "M" + number.ToString("D4");
            return numAdherent;
        }



        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }




        private void dateP_Click(object sender, EventArgs e)
        {

        }
        public bool verifierValeur(Control textbox, Label label)
        {

            if (string.IsNullOrWhiteSpace(textbox.Text))
            {
                MessageBox.Show("Veuillez remplir le champ  " + label.Text, "Champ Vide", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textbox.Text = "";
                textbox.ForeColor = Color.Black;
                textbox.Focus();
                textbox.Cursor = Cursors.IBeam;
                return false;
            }
            return true;
        }
        public bool verifierCombobox(System.Windows.Forms.ComboBox combox, Label label)
        {
            if (string.IsNullOrWhiteSpace(combox.Text) || combox.SelectedIndex == 0)
            {
                MessageBox.Show("Aucune élément sélectionné dans le champ  " + label.Text, "Champ Vide", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                combox.Focus();
                combox.Cursor = Cursors.Hand;
                return false;
            }
            return true;
        }

        private void btn_valide_Click(object sender, EventArgs e)
        {
            if (!verifierCombobox(typeInteraction, inter)) return;
            if (!verifierValeur(nomAdherent, nomA)) return;
            if (!verifierValeur(email_adherent, email)) return;
            if (!verifierValeur(adresse_adherent, adre)) return;
            if (!verifierValeur(metier_adherent, acti)) return;
            if (dateRetour.Text == "En attente...")
            {
                MessageBox.Show("Aucune élément sélectionné dans le champ  " + inter.Text, "Champ Vide", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                typeInteraction.Focus();
                return;
            }
            bool valide1 = false;
            bool valide2 = false;
            bool valide3 = false;
            // adherent
            string codeLivre = Id_Livre;
            string CodeMembre = DernierMembre();
            string Nom = nomAdherent.Text;
            string Email = email_adherent.Text;
            string metier = metier_adherent.Text.ToString();
            string Adresse = adresse_adherent.Text;
            string recupere = ID_Emprunte.Text;

            //emprunte
            string interaction = typeInteraction.SelectedItem.ToString();
            DateTime dateDeb = DateTime.Parse(dateDebut.Text);
            DateTime dateRet = DateTime.Parse(dateRetour.Text);
            DateTime heureDeb = DateTime.Parse(heureDebut.Text);
          
            try
            {
                using (MySqlConnection connection = dbconnection.GetConnection())
                {
                    if (connection.State == ConnectionState.Open)
                    {
                        string query = "INSERT INTO adherent(numAdherent,NomAdherent,Email,metier,Adresse)VALUES(@NumAdherent, @NomAdherent,@Email,@metier,@Adresse)";
                        using (MySqlCommand cmd = new MySqlCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@NumAdherent", CodeMembre);
                            cmd.Parameters.AddWithValue("@NomAdherent", Nom);
                            cmd.Parameters.AddWithValue("@Email", Email);
                            cmd.Parameters.AddWithValue("@metier", metier);
                            cmd.Parameters.AddWithValue("@Adresse", Adresse);

                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                valide1 = true;
                            }
                            else
                            {
                                MessageBox.Show("Verifier bien vos informations", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }
                        string ouvre = "UPDATE ouvrage SET NbrCopie = NbrCopie - 1 WHERE CodeLivre = @kody";
                        using (MySqlCommand cmd = new MySqlCommand(ouvre, connection))
                        {
                            cmd.Parameters.AddWithValue("@kody", codeLivre);

                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                valide1 = true;
                            }
                            else
                            {
                                MessageBox.Show("Verifier bien vos informations", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }

                        string prety = "INSERT INTO emprunte(numAdherent,Codelivre,dateDebut,dateRetour,HeureDebut,type_interaction, numRecuperation)VALUES(@NumAdherent,@code,@dateD,@dateF,@heureD,@type ,@num)";
                        using (MySqlCommand cmd = new MySqlCommand(prety, connection))
                        {
                            cmd.Parameters.AddWithValue("@NumAdherent", CodeMembre);
                            cmd.Parameters.AddWithValue("@code", codeLivre);
                            cmd.Parameters.AddWithValue("@dateD", dateDeb);
                            cmd.Parameters.AddWithValue("@dateF", dateRet);
                            cmd.Parameters.AddWithValue("@heureD", heureDeb);
                            cmd.Parameters.AddWithValue("@type", interaction);
                            cmd.Parameters.AddWithValue("@num", recupere);
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                valide2 = true;
                            }
                            else
                            {
                                MessageBox.Show("Erreur s'est produit lors de validation de l'emprunte", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }


                        if (valide1 == true && valide2 == true)
                        {
                            MessageBox.Show("Operation termniné avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            nomAdherent.Clear();
                            email_adherent.Clear();
                            metier_adherent.Clear();
                            typeInteraction.SelectedIndex = -1;
                            adresse_adherent.Clear();
                            ID_Emprunte.Text = DernierMembre() + "-" + codeLivre;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout de l'adherent:" + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void typeInteraction_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (typeInteraction.SelectedItem == "Lecture sur place")
            {
                dateRetour.Text = dateDebut.Text;
            }
            else if (typeInteraction.SelectedItem == "Prêt à domicile")
            {
                dateRetour.Text = DateTime.Now.AddDays(Reglage.Durer).ToString("dd/MM/yyyy");
            }
            else
            {
                dateRetour.Text = "En attente...";
            }
        }

        private void BtnAnnuler_Click(object sender, EventArgs e)
        {
            nomAdherent.Clear();
            email_adherent.Clear();
            metier_adherent.Clear();
            typeInteraction.SelectedIndex = -1;
            adresse_adherent.Clear();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_valide_MouseEnter(object sender, EventArgs e)
        {
            btn_valide.BackColor = Color.FromArgb(191, 115, 48);
            btn_valide.ForeColor = Color.White;
            btn_valide.FlatAppearance.BorderSize = 0;
        }

        private void btn_valide_MouseLeave(object sender, EventArgs e)
        {
            btn_valide.BackColor = Color.White;
            btn_valide.ForeColor = Color.FromArgb(191, 115, 48);
            btn_valide.FlatAppearance.BorderSize = 2;
        }

        private void BtnAnnuler_MouseEnter(object sender, EventArgs e)
        {
            BtnAnnuler.BackColor = Color.FromArgb(191, 115, 48);
            BtnAnnuler.ForeColor = Color.White;
            BtnAnnuler.FlatAppearance.BorderSize = 0;
        }

        private void BtnAnnuler_MouseLeave(object sender, EventArgs e)
        {
            BtnAnnuler.BackColor = Color.White;
            BtnAnnuler.ForeColor = Color.FromArgb(191, 115, 48);
            BtnAnnuler.FlatAppearance.BorderSize = 2;
        }
        int i;
        int y;
        private void EmprunteForm_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            y = 94;
            i = 163;
            this.Location = new Point(291, 163);
        }
        private void membre_timer_Tick(object sender, EventArgs e)
        {
            if (Opacity >= 1)
            {
                membre_timer.Stop();
            }
            else
            {
                Opacity += .05;
            }
            y += 3;
            this.Location = new Point(291, y);
            if (y >= i)
            {
                membre_timer.Stop();
            }
        }
    }
}
