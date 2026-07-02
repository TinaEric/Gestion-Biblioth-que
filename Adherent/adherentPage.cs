using GestionBibliotheque.composant;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static GestionBibliotheque.Adherent.parametre;
using static GestionBibliotheque.InfoUser;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace GestionBibliotheque.Adherents
{
    public partial class adherentPage : UserControl
    {
        private List<boxAdherent> listeAdherent = new List<boxAdherent>();
        private DatabaseManager databaseManager = new DatabaseManager();
        private DatabaseConnection dbconnection = new DatabaseConnection();
        string imageImport = "";
        string[] tab = { "Tous", "Lecture sur place", "Prêt à domicile", "Retard" };
        public adherentPage()
        {
            InitializeComponent();
            dbconnection = new DatabaseConnection();
            AfficherAdherent();
            underLine = new Panel
            {
                Size = new Size(170, 1),
                BackColor = Color.FromArgb(191, 115, 48),
                Visible = false,
                Location = new Point(138, 467),
            };
            aucun = new Label
            {
                Visible = false

            };
            RechercheMembre.TextChanged += (s, e) => filtreMembre();
            filtre_cat.Items.AddRange(new string[] { "Tous", "Lecture sur place", "Prêt à domicile", "Retard" });
            filtre_cat.SelectedIndex = 0;
            filtre_cat.SelectedIndexChanged += (s, e) => filtreMembre();

        }


        public void AfficherAdherent()
        {
            try
            {
                List<Membre> membres = databaseManager.GetMembreFromDatabase();
                if (membres.Count == 0)
                {
                   
                    return;
                }
               
                flowLayoutPanel1.Controls.Clear();
                flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
                foreach (Membre membre in membres)
                {
                    boxAdherent controle = new boxAdherent(membre)
                    {
                        NomAdherent = membre.NomAdherent,
                        NomAdherentCacher = membre.NomAdherent,
                        Email = membre.Email,
                        Adresse = membre.Adresse,
                        Telephone = membre.Telephone,
                        Metier = membre.Metier,
                        Activity = membre.Action,
                        IDMembre = membre.NumRecuperation,
                        DateRetour = membre.dateRetour
                    };

                    controle.Dock = DockStyle.Top;
                    controle.Margin = new Padding(10, 5, 10, 5);
                    //controle.ControleClique += LivreClique;
                    controle.Membreselected += afficherDetailMembre;
                    flowLayoutPanel1.Controls.Add(controle);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des adherents \n" + ex);
            }

        }


        private void afficherDetailMembre(Membre mpikambana)
        {
            foreach (var membre in flowLayoutPanel1.Controls.OfType<boxAdherent>())
            {
                membre.BackColor = Color.White;
                membre.panel2.BackColor = Color.White;
                membre.panel1.BackColor = Color.White;
                membre.pictureBox2.BackColor = Color.White;
                membre.pictureBox2.Image = Image.FromFile("D:\\Project C-sharp\\Icone\\VraiNoir.png");
                membre.nomLabel.ForeColor = Color.Black;
                membre.emailLabel.ForeColor = Color.Gray;
                membre.numero.ForeColor = Color.Gray;
                membre.ID_Membre.ForeColor = Color.Gray;
                membre.clique = false;

            }
            var selected = flowLayoutPanel1.Controls.OfType<boxAdherent>().FirstOrDefault(m => m.MembreData.NomAdherent == mpikambana.NomAdherent);
            if (selected != null)
            {
                selected.BackColor = Color.FromArgb(191, 115, 48);
                selected.panel2.BackColor = Color.FromArgb(191, 115, 48);
                selected.panel1.BackColor = Color.FromArgb(191, 115, 48);
                selected.pictureBox2.BackColor = Color.FromArgb(191, 115, 48);
                selected.pictureBox2.Image = Image.FromFile("D:\\Project C-sharp\\Icone\\VraiBlanc.png");
                selected.nomLabel.ForeColor = Color.White;
                selected.emailLabel.ForeColor = Color.Gainsboro;
                selected.numero.ForeColor = Color.Gainsboro;
                selected.ID_Membre.ForeColor = Color.Gainsboro;
                //if (mpikambana.ActivityPrincipal == "Etudiant(e)")
                //{
                //    selected.activ.Image = Image.FromFile("D:\\Project C-sharp\\Icone\\casquette-etudiants (1).png");
                //}
                //else
                //{
                //    selected.activ.Image = Image.FromFile("D:\\Project C-sharp\\Icone\\sacs (1).png");
                //}
                selected.clique = true;
            }
            if (mpikambana == null)
            {
                return;
            }
            id.Text = mpikambana.NumAdherent;
            codeMembre.Text = mpikambana.NumRecuperation;
            nom_adherent_info.Text = mpikambana.NomAdherent;
            email_adherent_info.Text = mpikambana.Email;
            adresse_adherent_info.Text = mpikambana.Adresse;
            metier.Text = mpikambana.Metier;
        }



        private void btn_supp_info_MouseEnter(object sender, EventArgs e)
        {
            btn_supp_info.ForeColor = System.Drawing.Color.White;
            btn_supp_info.BackColor = System.Drawing.Color.FromArgb(191, 115, 48);
            btn_supp_info.FlatAppearance.BorderSize = 0;
        }

        private void btn_supp_info_MouseLeave(object sender, EventArgs e)
        {
            btn_supp_info.ForeColor = System.Drawing.Color.FromArgb(191, 115, 48);
            btn_supp_info.BackColor = System.Drawing.Color.Transparent;
            btn_supp_info.FlatAppearance.BorderSize = 2;
            btn_supp_info.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(191, 115, 48);
        }

        private void btn_modifier_info_MouseEnter(object sender, EventArgs e)
        {
            btn_modifier_info.ForeColor = System.Drawing.Color.White;
            btn_modifier_info.BackColor = System.Drawing.Color.FromArgb(191, 115, 48);
            btn_modifier_info.FlatAppearance.BorderSize = 0;
        }

        private void btn_modifier_info_MouseLeave(object sender, EventArgs e)
        {

            btn_modifier_info.ForeColor = System.Drawing.Color.FromArgb(191, 115, 48);
            btn_modifier_info.BackColor = System.Drawing.Color.Transparent;
            btn_modifier_info.FlatAppearance.BorderSize = 2;
            btn_modifier_info.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(191, 115, 48);

        }



        private void btn_modifier_info_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(codeMembre.Text))
            {
                MessageBox.Show("Veuillez sélectionner un Adherent à Modifier.", "Attention!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string NomAdherent = nom_adherent_info.Text;
            string Email = email_adherent_info.Text;
            string Metier = metier.Text;
            string Adresse = adresse_adherent_info.Text;
          
            string numAdherent = id.Text;

            if (numAdherent == "" || NomAdherent == "" || Email == "" || Metier == "" || Adresse == "")
            {
                MessageBox.Show("Veuillez remplir les champs vide...", "Champ vide", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                using (MySqlConnection connection = dbconnection.GetConnection())
                {
                    if (connection.State == ConnectionState.Open)
                    {
                        string query = "UPDATE adherent SET NomAdherent = @NomAdherent,Email = @email, Adresse = @Adresse, metier = @metier WHERE numAdherent = @numAdherent";
                        using (MySqlCommand cmd = new MySqlCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@NomAdherent", NomAdherent);
                            cmd.Parameters.AddWithValue("@email", Email);
                            cmd.Parameters.AddWithValue("@Adresse", Adresse);
                            cmd.Parameters.AddWithValue("@metier", Metier);
                         
                            cmd.Parameters.AddWithValue("@numAdherent", numAdherent);
                            int verifier = cmd.ExecuteNonQuery();
                            if (verifier > 0)
                            {
                                AfficherAdherent();
                                MessageBox.Show("Modification enregistrée avec succés ! ", "Succés", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Une problème survenue lors de modificaion ! ", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Une Erreur s'est produit, Veuillez attendre quelques Secondes !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        public void EffaceDetailMembre()
        {
            codeMembre.Text = "*********";
            nom_adherent_info.Text = "";
            email_adherent_info.Text = "";
            adresse_adherent_info.Text = "";
            metier.Text = "";
          
            
        }

        private void btn_supp_info_Click(object sender, EventArgs e)
        {
            if (droitUser.roleUser == "Bibliothècaire")
            {
                MessageBox.Show("Désolé,Vous n'avez pas le droit de supprimer un Adhérent!", "Attention!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(codeMembre.Text))
            {
                MessageBox.Show("Veuillez sélectionner un adhérent à supprimer.", "Attention!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string numAdherent = id.Text;
            string nomAdherent = nom_adherent_info.Text;
            DialogResult confirm = MessageBox.Show("Voulez-vous Vraiment supprimer définitivement '" + nomAdherent + "'?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection connection = dbconnection.GetConnection())
                    {
                        if (connection.State == ConnectionState.Open)
                        {

                            string query = "DELETE FROM emprunte  WHERE numAdherent = @num";
                            using (MySqlCommand command = new MySqlCommand(query, connection))
                            {
                                command.Parameters.AddWithValue("@num", numAdherent);
                                command.ExecuteNonQuery();
                            }
                            string adh = "DELETE FROM adherent  WHERE numAdherent = @num";
                            using (MySqlCommand command = new MySqlCommand(adh, connection))
                            {
                                command.Parameters.AddWithValue("@num", numAdherent);

                                int verifier = command.ExecuteNonQuery();
                                if (verifier > 0)
                                {
                                    AfficherAdherent();
                                    EffaceDetailMembre();
                                    MessageBox.Show("Un adhérent est supprimé definivement avec succés.", "Succés", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    MessageBox.Show("Aucun suppression effectuée! ", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                }

                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Une Erreur s'est produit, Veuillez attendre quelques Secondes !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }



        private void filtreMembre()
        {
            DateTime now = DateTime.Now;
            int valiny = 0;
            string recherche = RechercheMembre.Text;
            string select = filtre_cat.SelectedItem.ToString();
            bool visible = false;
            if (!tab.Contains(select)) return;
            if (recherche == "Tapez pour rechercher...") recherche = "";
            foreach (var membre in flowLayoutPanel1.Controls.OfType<boxAdherent>())
            {
                flowLayoutPanel1.BackColor = Color.FromArgb(240,240,240);
                membre.Visible = true;
            }
            foreach (var membre in flowLayoutPanel1.Controls.OfType<boxAdherent>())
            {

                if (!string.IsNullOrWhiteSpace(membre.NomAdherentCacher))
                {
                    bool mot = membre.NomAdherentCacher.ToLower().Contains(recherche.ToLower()) || string.IsNullOrWhiteSpace(recherche);
                    bool filtre = string.IsNullOrEmpty(select) || select == "Tous" || membre.Activity == select || (select == "Retard" && membre.DateRetour < now && membre.Activity == "Prêt à domicile");
                    membre.Visible = mot && filtre;
                    EffaceDetailMembre();

                    if (membre.Visible)
                    {
                        visible = true;
                    }
                }
            }
            aucun.Visible = !visible;
            if (!visible)
            {
                //Panel aucune = new();
                //aucune.Visible = true;
                //aucune.Dock = DockStyle.Fill;
                //aucune.BackColor = Color.Red;
                flowLayoutPanel1.Controls.Add(aucun);
                //MessageBox.Show($"Panel = {AucunResult.Visible} \n visible =  {visible}");
            }
            else
            {
                flowLayoutPanel1.Controls.Remove(aucun);
            }
            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout();
            flowLayoutPanel1.Refresh();
        }


        private void TextRecherche_TextChanged(object sender, EventArgs e)
        {

        }

        private void RechercheMembre_Enter(object sender, EventArgs e)
        {
            if (RechercheMembre.Text == "Tapez pour rechercher...")
            {
                RechercheMembre.Text = "";
                RechercheMembre.ForeColor = Color.Black; // changer le texte
            }

        }

        private void btn_supp_info_MouseEnter_1(object sender, EventArgs e)
        {
            btn_supp_info.ForeColor = System.Drawing.Color.White;
            btn_supp_info.BackColor = System.Drawing.Color.FromArgb(191, 115, 48);
            btn_supp_info.FlatAppearance.BorderSize = 0;
        }

        private void btn_supp_info_MouseLeave_1(object sender, EventArgs e)
        {
            btn_supp_info.ForeColor = System.Drawing.Color.FromArgb(191, 115, 48);
            btn_supp_info.BackColor = System.Drawing.Color.Transparent;
            btn_supp_info.FlatAppearance.BorderSize = 2;
            btn_supp_info.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(191, 115, 48);
        }

        private void btn_modifier_info_MouseEnter_1(object sender, EventArgs e)
        {
            btn_modifier_info.ForeColor = System.Drawing.Color.White;
            btn_modifier_info.BackColor = System.Drawing.Color.FromArgb(191, 115, 48);
            btn_modifier_info.FlatAppearance.BorderSize = 0;
        }

        private void btn_modifier_info_MouseLeave_1(object sender, EventArgs e)
        {
            btn_modifier_info.ForeColor = System.Drawing.Color.FromArgb(191, 115, 48);
            btn_modifier_info.BackColor = System.Drawing.Color.Transparent;
            btn_modifier_info.FlatAppearance.BorderSize = 2;
            btn_modifier_info.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(191, 115, 48);

        }
    }
}