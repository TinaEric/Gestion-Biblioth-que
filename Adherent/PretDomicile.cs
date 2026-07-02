using GestionBibliotheque.Adherents;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static GestionBibliotheque.InfoUser;

namespace GestionBibliotheque.Adherent
{
    public partial class PretDomicile : UserControl
    {
        private List<boxAdherent> listeAdherent = new List<boxAdherent>();
        private DatabaseManager databaseManager = new DatabaseManager();
        private DatabaseConnection dbconnection = new DatabaseConnection();
        string imageImport = "";
        string[] tab = { "Tous", "Restitution aujourd'hui", "Restitution en Retard", "Encours" };
        public PretDomicile()
        {
            InitializeComponent();
            dbconnection = new DatabaseConnection();
            AfficherAdherent();
            vide = new Panel
            {
                Visible = false,
            };
            aucun = new Label
            {
                Visible = true

            };
            RechercheMembre.TextChanged += (s, e) => filtreMembre();
            filtre_cat.Items.AddRange(new string[] { "Tous", "Restitution aujourd'hui", "Restitution en Retard", "Encours" });
            filtre_cat.SelectedIndex = 0;
            filtre_cat.SelectedIndexChanged += (s, e) => filtreMembre();
        }

        public void Actualiser()
        {
            RechercheMembre.Text = "Tapez pour rechercher...";
            RechercheMembre.ForeColor = Color.Gray;
            filtre_cat.SelectedIndex = 0;
            AfficherAdherent();
            EffaceDetailMembre();
        }


        public void AfficherAdherent()
        {
            int x = 0;
            int z = 0;
            try
            {
                List<Membre> membres = databaseManager.GetMembreFromDatabase();
                if (membres.Count == 0)
                {
                    vide.Visible = true;
                    return;
                }
                vide.Visible = false;
                flowLayoutPanel1.Controls.Clear();
                flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
                foreach (Membre membre in membres)
                {
                    x++;
                    if (membre.Action == "Prêt à domicile")
                    {
                        boxAdherent controle = new boxAdherent(membre)
                        {
                            NomAdherent = membre.NomAdherent,
                            NomAdherentCacher = membre.NomAdherent,
                            Email = membre.Email,
                            Adresse = membre.Adresse,
                            Metier = membre.Metier,
                            Activity = membre.Action,
                            IDMembre = membre.NumRecuperation,
                            DateRetour = membre.dateRetour,
                            Etat = etat(membre.dateRetour),
                        };

                        controle.Dock = DockStyle.Top;
                        controle.Margin = new Padding(10, 5, 10, 5);
                        //controle.ControleClique += LivreClique;
                        controle.Membreselected += afficherDetailMembre;
                        flowLayoutPanel1.Controls.Add(controle);
                    }
                    else
                    {
                        z++;
                    }
                }
                if (z == x)
                {
                    flowLayoutPanel1.Controls.Add(vide);
                    vide.Visible = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des adherents \n" + ex);
            }

        }
        public string etat(DateTime retour)
        {
            DateTime now = DateTime.Now;
            string description = "";
            TimeSpan diff = retour - now;
            if (diff.Days == 0)
            {
                description = "Restitution aujourd'hui";
            }
            else if (diff.Days < 0)
            {
                description = "Restitution en Retard";
            }
            else
            {
                description = "Encours";
            }
            return description;
        }


        private void afficherDetailMembre(Membre mpikambana)
        {
            foreach (var membre in flowLayoutPanel1.Controls.OfType<boxAdherent>())
            {
                membre.BackColor = Color.FromArgb(250, 250, 250);
                membre.panel2.BackColor = Color.FromArgb(250, 250, 250);
                membre.panel1.BackColor = Color.FromArgb(250, 250, 250);
                membre.pictureBox2.BackColor = Color.FromArgb(250, 250, 250);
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
            //tel_adherent_info.Text = mpikambana.Telephone;
            metier.Text = mpikambana.Metier;
            LabDate.Text = mpikambana.dateRetour.ToString("dd MMM yyyy");
            LabEtat.Text = etat(mpikambana.dateRetour);
            LabTitre.Text = mpikambana.TitreLivre;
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

            if (string.IsNullOrEmpty(nom_adherent_info.Text))
            {
                MessageBox.Show("Veuillez sélectionner un Adherent à Modifier.", "Attention!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string NomAdherent = nom_adherent_info.Text;
            string Email = email_adherent_info.Text;
            string Metier = metier.Text;
            string Adresse = adresse_adherent_info.Text;
            //string Telephone = tel_adherent_info.Text;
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
                            //cmd.Parameters.AddWithValue("@telephone", Telephone);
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
            LabTitre.Text = "********";
            LabEtat.Text = "********";
            LabDate.Text = "********";
        }

        private void btn_supp_info_Click(object sender, EventArgs e)
        {
            if (droitUser.roleUser == "Bibliothècaire")
            {
                MessageBox.Show("Désolé,Vous n'avez pas le droit de supprimer un Adhérent!", "Attention!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(nom_adherent_info.Text))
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
            //DateTime now = DateTime.Now;
            //int valiny = 0;
            string recherche = RechercheMembre.Text;
            string select = filtre_cat.SelectedItem.ToString();
            int x = 0;
            int z = 0;
            if (!tab.Contains(select)) return;
            if (recherche == "Tapez pour rechercher...") recherche = "";

            aucun.AutoSize = true;
            aucun.Font = new Font("Century Gothic", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            aucun.Location = new Point(129, 145);
            aucun.Name = "aucun";
            aucun.Size = new Size(148, 16);
            aucun.TabIndex = 1;
            aucun.Text = "Aucune résultat trouvé !";
            aucun.Visible = true;
            vide.Controls.Add(aucun);
            vide.Size = new Size(333, 267);
            vide.TabIndex = 2;
            vide.Visible = false;

            foreach (var membre in flowLayoutPanel1.Controls.OfType<boxAdherent>())
            {
                flowLayoutPanel1.BackColor = Color.FromArgb(240, 240, 240);
                membre.Visible = true;
            }
            foreach (var membre in flowLayoutPanel1.Controls.OfType<boxAdherent>())
            {

                if (!string.IsNullOrWhiteSpace(membre.NomAdherentCacher))
                {
                    x++;
                    bool mot = membre.NomAdherentCacher.ToLower().Contains(recherche.ToLower()) || string.IsNullOrWhiteSpace(recherche);
                    bool filtre = string.IsNullOrEmpty(select) || select == "Tous" || membre.Etat == select;
                    membre.Visible = mot && filtre;
                    EffaceDetailMembre();
                    //|| (select == "Retard" && membre.DateRetour < now && membre.Activity == "Prêt à domicile")
                    if (membre.Visible == false)
                    {
                        z++;
                    }
                }
            }
            if (x == z)
            {
                vide.Visible = true;
                flowLayoutPanel1.Controls.Add(vide);
            }

            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout();
            flowLayoutPanel1.Refresh();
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
            btn_supp_info.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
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
            btn_modifier_info.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            btn_modifier_info.FlatAppearance.BorderSize = 2;
            btn_modifier_info.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(191, 115, 48);

        }

        private void adresse_adherent_info_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
