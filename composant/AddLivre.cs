//using Bunifu.UI.WinForms.Helpers.Transitions;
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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static GestionBibliotheque.Adherent.parametre;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace GestionBibliotheque.composant
{
    public partial class AddLivre : Form
    {

        DatabaseConnection dbconnection = new DatabaseConnection();
        public string imageImport = "";
        string[] Pardefaut = { "Auteur de livre...", "Genre du livre...", "Statut du livre...", DateTime.Now.ToString("dd/MM/yyyy") };
        public AddLivre()
        {
            InitializeComponent();
            categorie_livre.Items.Add("Genre du livre...");
            Emplacement_livre.Items.Add("Statut du livre...");
            categorie_livre.SelectedIndex = 0;
            Emplacement_livre.SelectedIndex = 0;
            categorie_livre.Items.AddRange(new string[] { "Roman", "Science-fiction", "Histoire", "Conte", "Mystère" });
            categorie_livre.DrawItem += categorie_livre_DrawItem;
            Emplacement_livre.DrawItem += statut_livre_DrawItem;
            dateP_livre.Value = DateTime.Now;
            toolTip1 = new System.Windows.Forms.ToolTip();
            toolTip1.SetToolTip(copie_livre, "Nombre positif et Chiffre");
            try
            {
                Emplacement_livre.Items.Clear();
                Emplacement_livre.Items.AddRange(new string[] { });
                for (int k = 0; k < Reglage.Armoire; k++)
                {
                    object arm = $"Armoire {k + 1}";
                    Emplacement_livre.Items.Insert(k, arm);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kopy elah: \n \n " + ex);
            }
        }

        private void btn_affiche_livre_Click(object sender, EventArgs e)
        {
            Accueil accueil = new Accueil();
            accueil.actualiser();
            this.Hide();
        }

       
        private void EffaceValeur(object sender, EventArgs e)
        {
            Control ctrl = sender as Control;
            foreach (string Val in Pardefaut)
            {
                if (ctrl.Text == Val)
                {
                    ctrl.Text = "";
                    ctrl.ForeColor = Color.Black;
                    break;
                }
            }
        }
        private void image_livre_info_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Title = "Selectionner un image";
                dialog.Filter = "Image Files (*.jpg; *.png)|*.jpg; *.png";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    image_livre_info.BackgroundImage = null;
                    imageImport = dialog.FileName;
                    image_livre_info.ImageLocation = imageImport;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible d'importer un image!", "Message d'Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public string DernierLivre()
        {
            string id = "L0000";
            try
            {
                using (MySqlConnection connection = dbconnection.GetConnection())
                {
                    if (connection.State == ConnectionState.Open)
                    {
                        string query = "SELECT CodeLivre FROM ouvrage ORDER BY CodeLivre DESC LIMIT 1 ";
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
            string codeLivre = "L" + number.ToString("D4");
            return codeLivre;
        }


        private void btn_ajout_Livre_Click(object sender, EventArgs e)
        {
            //verifiena aby aloa
            if (!verifierValeur(code_livre, label12)) return;
            if (!verifierValeur(titre_livre, label3)) return;
            if (!verifierValeur(Auteur_livre, label6)) return;
            if (!verifierCombobox(categorie_livre, label4)) return;
            if (!verifierCombobox(Emplacement_livre, label1)) return;
            //if (!verifierValeur(dateP_livre, label8)) return;
            if (!verifierValeur(copie_livre, label10)) return;
            if (!char.IsDigit(copie_livre.Text[copie_livre.Text.Length - 1]))
            {
                MessageBox.Show("Nombre de copie est invalide,Veuillez saisir un chiffre", "Nombre invalide", MessageBoxButtons.OK, MessageBoxIcon.Error);
                copie_livre.Focus();
                error.Visible = true;
                error.Text = "...Lettre interdit! veuillez saisir un chiffre...";
                return;
            }
            if (string.IsNullOrWhiteSpace(imageImport))
            {
                MessageBox.Show("Veuillez selectionner un image", "Champ Vide", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // affectena am variable am zai
            string codeLivre = DernierLivre();
            string codeIsbn = code_livre.Text;
            string titre = titre_livre.Text;
            string auteur = Auteur_livre.Text;
            DateTime dateP = dateP_livre.Value;
            string categorie = categorie_livre.SelectedItem.ToString();
            string emplacement = Emplacement_livre.SelectedItem.ToString();
            string statut = "";
            int nbrLivre = int.Parse(copie_livre.Text);
            if (nbrLivre <= Reglage.Exemplaire)
            {
                statut = "Occupé";
            }
            else
            {
                statut = "Libre";
            }

            try
            {
                using (MySqlConnection connection = dbconnection.GetConnection())
                {
                    if (connection.State == ConnectionState.Open)
                    {
                        string verifie = "SELECT * FROM ouvrage WHERE CodeLivre = @code";
                        using (MySqlCommand command = new MySqlCommand(verifie, connection))
                        {
                            command.Parameters.AddWithValue("@code", codeLivre);
                            using (MySqlDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read()) // si existe
                                {
                                    MessageBox.Show("Désolé, cette livre existe déjà dans notre bibliothèque!", "Confusion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    reader.Close();
                                    return;
                                }
                                reader.Close();
                            }
                        }
                        string query = "INSERT INTO ouvrage(CodeLivre,Titre,Auteur,Categorie,datePublication,statut,ImageLivre,NbrCopie,CodeISBN,Emplacement)VALUES(@code,@titre,@auteur,@categorie,@dateP,@statut,@image,@copie,@isbn,@place)";
                        using (MySqlCommand cmd = new MySqlCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@code", codeLivre);
                            cmd.Parameters.AddWithValue("@titre", titre);
                            cmd.Parameters.AddWithValue("@auteur", auteur);
                            cmd.Parameters.AddWithValue("@categorie", categorie);
                            cmd.Parameters.AddWithValue("@dateP", dateP);
                            cmd.Parameters.AddWithValue("@statut", statut);
                            cmd.Parameters.AddWithValue("@image", imageImport);
                            cmd.Parameters.AddWithValue("@copie", nbrLivre);
                            cmd.Parameters.AddWithValue("@isbn", codeIsbn);
                            cmd.Parameters.AddWithValue("@place", emplacement);

                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Un livre est ajouté avec succès", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                code_livre.Clear();
                                titre_livre.Clear();
                                Auteur_livre.Clear();
                                categorie_livre.SelectedIndex = -1;
                                Emplacement_livre.SelectedIndex = -1;
                                dateP_livre.Value = DateTime.Now;
                                copie_livre.Clear();
                                image_livre_info.Image = null;
                                image_livre_info.BackgroundImage = Image.FromFile("D:\\Project C-sharp\\Icone\\Ajouter Noir.png");
                                Accueil accueil = new Accueil();
                                accueil.actualiser();
                                ouvragePage actualiser = new ouvragePage();
                                actualiser.AfficherLivres();
                                actualiser.EffaceDetailLivre();
                            }
                            else
                            {
                                MessageBox.Show("Echec de l'enregistrement.", "Echoué", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout du livre: \n" + ex, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public bool verifierValeur(Control textbox, Label label)
        {
            //bool oui = false;
            //foreach (string Val in Pardefaut)
            //{
            //    if (textbox.Text == Val) oui = true;
            //}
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

        private void btn_annuler_livre_Click(object sender, EventArgs e)
        {
            code_livre.Clear();
            titre_livre.Clear();
            Auteur_livre.Clear();
            categorie_livre.SelectedIndex = -1;
            Emplacement_livre.SelectedIndex = -1;
            dateP_livre.Value = DateTime.Now;
            copie_livre.Clear();
        }

        private void btn_ajout_Livre_MouseEnter(object sender, EventArgs e)
        {
            btn_ajout_Livre.ForeColor = System.Drawing.Color.White;
            btn_ajout_Livre.BackColor = System.Drawing.Color.FromArgb(191, 115, 48);
            btn_ajout_Livre.FlatAppearance.BorderSize = 0;
        }

        private void btn_ajout_Livre_MouseLeave(object sender, EventArgs e)
        {
            btn_ajout_Livre.ForeColor = System.Drawing.Color.FromArgb(191, 115, 48);
            btn_ajout_Livre.BackColor = System.Drawing.Color.Transparent;
            btn_ajout_Livre.FlatAppearance.BorderSize = 2;
            btn_ajout_Livre.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(191, 115, 48);

        }

        private void btn_annuler_livre_MouseEnter(object sender, EventArgs e)
        {
            btn_annuler_livre.ForeColor = System.Drawing.Color.White;
            btn_annuler_livre.BackColor = System.Drawing.Color.FromArgb(191, 115, 48);
            btn_annuler_livre.FlatAppearance.BorderSize = 0;
        }

        private void btn_annuler_livre_MouseLeave(object sender, EventArgs e)
        {
            btn_annuler_livre.ForeColor = System.Drawing.Color.FromArgb(191, 115, 48);
            btn_annuler_livre.BackColor = System.Drawing.Color.Transparent;
            btn_annuler_livre.FlatAppearance.BorderSize = 2;
            btn_annuler_livre.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(191, 115, 48);
        }

        private void statut_livre_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();
            Color couleuText = Color.Black;
            Color couleurFond = Color.White;
            string text = Emplacement_livre.Items[e.Index].ToString();
            if (text == "Statut du livre...")
            {
                couleuText = Color.Gray;
            }

            using (SolidBrush brush = new SolidBrush(couleurFond)) e.Graphics.FillRectangle(brush, e.Bounds);

            using (SolidBrush brushText = new SolidBrush(couleuText)) e.Graphics.DrawString(text, e.Font, brushText, e.Bounds);

            e.DrawFocusRectangle();
        }

        private void categorie_livre_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();
            Color couleuText = Color.Black;
            Color couleurFond = Color.White;
            string text = categorie_livre.Items[e.Index].ToString();
            if (text == "Genre du livre...")
            {
                couleuText = Color.Gray;
            }

            using (SolidBrush brush = new SolidBrush(couleurFond)) e.Graphics.FillRectangle(brush, e.Bounds);

            using (SolidBrush brushText = new SolidBrush(couleuText)) e.Graphics.DrawString(text, e.Font, brushText, e.Bounds);

            e.DrawFocusRectangle();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }



        private void code_livre_Enter(object sender, EventArgs e)
        {

        }

        private void copie_livre_TextChanged(object sender, EventArgs e)
        {
            string nombre = copie_livre.Text;
            if (nombre == "")
            {
                error.Visible = false;
                return;
            }
            if (nombre != "" && !char.IsDigit(nombre[nombre.Length - 1]))
            {
                copie_livre.Focus();
                error.Visible = true;
                error.Text = "...Lettre interdit! veuillez saisir un chiffre...";
            }
            else
            {
                if (int.Parse(nombre) < 0 && nombre != "")
                {
                    copie_livre.Focus();
                    error.Visible = true;
                    error.Text = "...Nombre de copie negatif n'est pas valide ...";
                }
                else
                {
                    error.Visible = false;
                }
            }
        }

        private void copie_livre_KeyPress(object sender, KeyPressEventArgs e)
        {
            //int taille = 4;
            //string kody = code_livre.Text;
            //if (kody == "") return;
            //if (kody.Length >= taille && e.KeyChar != (char)Keys.Back)
            //{
            //    e.Handled = true;
            //}
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        int i;
        int y;
        private void addLivre_timer_Tick(object sender, EventArgs e)
        {
            if (Opacity >= 1)
            {
                addLivre_timer.Stop();
            }
            else
            {
                Opacity += .05;
            }
            y += 3;
            this.Location = new Point(268, y);
            if (y >= i)
            {
                addLivre_timer.Stop();
            }
        }

        private void AddLivre_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            y = 94;
            i =150;
            this.Location = new Point(268,150);
        }
    }
}
