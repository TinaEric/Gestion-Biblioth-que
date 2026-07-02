using GestionBibliotheque.Adherent;
using GestionBibliotheque.Emprunte;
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

namespace GestionBibliotheque.composant
{
    public partial class LivrePage : UserControl
    {
        private List<boxlivre> listeLivres = new List<boxlivre>();
        private DatebaseManager databaseManager = new DatebaseManager();
        private DatabaseConnection dbconnection = new DatabaseConnection();
        string imageImport = "";
        string sary = "";
        string[] tab = { "Tous", "Roman", "Science-fiction", "Histoire", "Conte", "Mystère" };
        string[] tab2 = { "Tous", "Libre", "Occupé" };
        string IDLivre = "";
        public static int BookX, BookY;
        public LivrePage()
        {
            InitializeComponent();
            AfficherLivres();
            TextRecherche.TextChanged += (s, e) => filtreLivre();
            filtre_cat.Items.AddRange(new string[] { "Tous", "Roman", "Science-fiction", "Histoire", "Conte", "Mystère" });
            filtre_statut.Items.AddRange(new string[] { "Tous", "Libre", "Occupé" });
            filtre_cat.SelectedIndex = 0;
            filtre_statut.SelectedIndex = 0;

            filtre_cat.SelectedIndexChanged += (s, e) => filtreLivre();
            filtre_statut.SelectedIndexChanged += (s, e) => filtreLivre();
            categorie_livre_info.Items.AddRange(new string[] { "Roman", "Science-fiction", "Histoire", "Conte", "Mystère" });
            categorie_livre_info.DrawItem += categorie_livre_info_DrawItem;
            emplacement.DrawItem += statut_livre_info_DrawItem;

            vide = new Panel
            {
                Visible = false,
            };
            aucun = new Label
            {
                Visible = true

            };

        }

        public void Actualiser()
        {
            TextRecherche.Text = "Tapez pour rechercher...";
            TextRecherche.ForeColor = Color.Gray;
            filtre_cat.SelectedIndex = 0;
            filtre_statut.SelectedIndex = 0;
            AfficherLivres();
            EffaceDetailLivre();
        }

        public void AfficherLivres()
        {
            try
            {
                emplacement.Items.Clear();
                emplacement.Items.AddRange(new string[] { });
                for (int k = 0; k < Reglage.Armoire; k++)
                {
                    object arm = $"Armoire {k + 1}";
                    emplacement.Items.Insert(k, arm);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kopy elah: \n \n " + ex);
            }
            int x = 0;
            int z = 0;
            try
            {
                List<Livre> Livres = databaseManager.GetLivreFromDatabase();
                if (Livres.Count == 0)
                {
                    vide.Visible = true;
                    return;
                }
                vide.Visible = false;
                flowLayoutPanel1.Controls.Clear();
                flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
                foreach (Livre livre in Livres)
                {
                    x++;
                    boxlivre controle = new boxlivre(livre)
                    {
                        Titre = livre.Titre,
                        Auteur = livre.Auteur,
                        DatePublication = livre.DatePublication.ToString("dd MMM yyyy"),
                        ImageLivre = File.Exists(livre.ImageLivre) ? livre.ImageLivre : "D:\\Project C-sharp\\Icone\\pardefaut.png",
                        Categorie = livre.Categorie,
                        TitreCaher = livre.Titre,
                        statut = livre.Statut,
                        nbrCopie = livre.NbrCopie
                    };

                    controle.Dock = DockStyle.Top;
                    controle.Margin = new Padding(10, 5, 10, 5);

                    //controle.ControleClique += LivreClique;
                    controle.livreselected += afficherDetailLivre;
                    flowLayoutPanel1.Controls.Add(controle);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des livres");
            }
        }

        public void afficherDetailLivre(Livre boky)
        {
            foreach (var livre in flowLayoutPanel1.Controls.OfType<boxlivre>())
            {
                livre.BackColor = Color.FromArgb(250, 250, 250);
                livre.panel2.BackColor = Color.FromArgb(250, 250, 250);
                livre.panel1.BackColor = Color.FromArgb(250, 250, 250);
                livre.pictureBox2.BackColor = Color.FromArgb(250, 250, 250);
                livre.pictureBox2.Image = Image.FromFile("D:\\Project C-sharp\\Icone\\VraiNoir.png");
                livre.titreLabel.ForeColor = Color.Black;
                livre.auteurLabel.ForeColor = Color.Gray;
                livre.dateLabel.ForeColor = Color.Gray;
                livre.clique = false;
                emplacement.Text = "";
                EffaceDetailLivre();
              
            }
            var selected = flowLayoutPanel1.Controls.OfType<boxlivre>().FirstOrDefault(b => b.LivreData.CodeLivre == boky.CodeLivre);
            if (selected != null)
            {
                selected.BackColor = Color.FromArgb(191, 115, 48);
                selected.panel2.BackColor = Color.FromArgb(191, 115, 48);
                selected.panel1.BackColor = Color.FromArgb(191, 115, 48);
                selected.pictureBox2.BackColor = Color.FromArgb(191, 115, 48);
                selected.pictureBox2.Image = Image.FromFile("D:\\Project C-sharp\\Icone\\VraiBlanc.png");
                selected.titreLabel.ForeColor = Color.White;
                selected.auteurLabel.ForeColor = Color.Gainsboro;
                selected.dateLabel.ForeColor = Color.Gainsboro;
                selected.clique = true;
            }
            if (boky == null)
            {
                MessageBox.Show("Aucune livre trouvé!");
                return;
            }
            titre_livre_info.Text = boky.Titre;
            code_livre_info.Text = boky.CodeISBN;
            Auteur_livre_info.Text = boky.Auteur;
            categorie_livre_info.SelectedItem = boky.Categorie;
            datePub_livre_info.Text = boky.DatePublication.ToString("dd MMM yyyy");
            emplacement.SelectedItem = boky.Emplacement;
            statut_livre_info.Text = boky.Statut;
            copie_livre_info.Text = boky.NbrCopie.ToString();
            image_livre_info.Image = File.Exists(boky.ImageLivre) ? Image.FromFile(boky.ImageLivre) : Image.FromFile("D:\\Project C-sharp\\Icone\\pardefaut.png");
            imageImport = File.Exists(boky.ImageLivre) ? boky.ImageLivre : imageImport;
            sary = File.Exists(boky.ImageLivre) ? boky.ImageLivre : sary;
            IDLivre = boky.CodeLivre;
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
            btn_supp_info.BackColor = System.Drawing.Color.FromArgb(250,250,250);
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
            btn_modifier_info.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            btn_modifier_info.FlatAppearance.BorderSize = 2;
            btn_modifier_info.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(191, 115, 48);

        }


        private void image_livre_info_Click(object sender, EventArgs e)
        {

            try
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "Image Files (*.jpg; *.png)|*.jpg; *.png";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    imageImport = dialog.FileName;
                    image_livre_info.ImageLocation = imageImport;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible d'importer un image!", "Message d'Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_modifier_info_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(code_livre_info.Text))
            {
                MessageBox.Show("Veuillez sélectionner un livre à Modifier.", "Attention!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string codeLivre = IDLivre;
            string codeisbn = code_livre_info.Text;
            string titre = titre_livre_info.Text;
            string categorie = categorie_livre_info.Text;
            string auteur = Auteur_livre_info.Text;
            string Place = emplacement.Text;
            string dateBox = datePub_livre_info.Text;
            int nbr = Convert.ToInt32(copie_livre_info.Text);
            string statut = "";
            if (nbr <= Reglage.Exemplaire)
            {
                statut = "Occupé";
            }
            else
            {
                statut = "Libre";
            }

            if (codeisbn == "" || titre == "" || categorie == "" || auteur == "" || Place == "" || copie_livre_info.Text == "" || dateBox == "")
            {
                MessageBox.Show("Veuillez remplir les champs vide...", "Champ vide", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DateTime dateVrai = DateTime.ParseExact(dateBox, "dd MMM yyyy", CultureInfo.CreateSpecificCulture("fr-FR"));
            DateTime datePub;

            if (DateTime.TryParse(dateBox, out datePub))
            {
                DateTime.TryParse(dateBox, out datePub);
            }
            else
            {
                MessageBox.Show("Format du date invalide. veuillez entrer une date valide.");
                return;
            }
            string PrecImage = getimage(codeLivre);
            string SuvImage = imageImport;
            if (string.IsNullOrEmpty(SuvImage) || !File.Exists(SuvImage))
            {
                SuvImage = PrecImage;
            }
            //if (string.IsNullOrEmpty(photo))
            //{
            //    MessageBox.Show("Image inseré introuvable!","Problème d'image",MessageBoxButtons.OK,MessageBoxIcon.Error);
            //    return;
            //}

            try
            {
                using (MySqlConnection connection = dbconnection.GetConnection())
                {
                    if (connection.State == ConnectionState.Open)
                    {
                        string query = "UPDATE ouvrage SET Titre = @titre, Auteur = @auteur ,Categorie = @categorie, DatePublication = @datePub, Statut = @statut, ImageLivre = @image , nbrCopie = @nombre, CodeISBN = @isbn,Emplacement = @place WHERE CodeLivre = @codeLivre";
                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@codeLivre", codeLivre);
                            command.Parameters.AddWithValue("@titre", titre);
                            command.Parameters.AddWithValue("@auteur", auteur);
                            command.Parameters.AddWithValue("@categorie", categorie);
                            command.Parameters.AddWithValue("@datePub", dateVrai);
                            command.Parameters.AddWithValue("@statut", statut);
                            command.Parameters.AddWithValue("@place", Place);
                            command.Parameters.AddWithValue("@image", SuvImage);
                            command.Parameters.AddWithValue("@nombre", nbr);
                            command.Parameters.AddWithValue("@isbn", codeisbn);
                            int verifier = command.ExecuteNonQuery();
                            if (verifier > 0)
                            {
                                AfficherLivres();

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

        private string getimage(string code)
        {
            string chemin = "";
            try
            {

                using (MySqlConnection connection = dbconnection.GetConnection())
                {
                    if (connection.State == ConnectionState.Open)
                    {
                        string query = "SELECT ImageLivre FROM ouvrage WHERE CodeLivre = @codeLivre";
                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@codeLivre", code);
                            object result = command.ExecuteScalar();
                            if (result != null)
                            {
                                chemin = result.ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur de recuperation de l'image", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return chemin;
        }
        public void EffaceDetailLivre()
        {
            titre_livre_info.Text = "";
            code_livre_info.Text = "";
            Auteur_livre_info.Text = "";
            categorie_livre_info.Text = "";
            emplacement.Text = "";
            datePub_livre_info.Text = "";
            statut_livre_info.Text = "****";
            copie_livre_info.Text = "";
            image_livre_info.Image = null;
        }

        private void btn_supp_info_Click(object sender, EventArgs e)
        {
            if (droitUser.roleUser == "Bibliothècaire")
            {
                MessageBox.Show("Désolé,Vous n'avez pas le droit de supprimer un livre!", "Attention!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(code_livre_info.Text))
            {
                MessageBox.Show("Veuillez sélectionner un livre à supprimer.", "Attention!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string codeLivre = IDLivre;
            string titre = titre_livre_info.Text;
            DialogResult confirm = MessageBox.Show("Voulez-vous Vraiment supprimer le livre '" + titre + "'?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection connection = dbconnection.GetConnection())
                    {
                        if (connection.State == ConnectionState.Open)
                        {
                            string query = "DELETE FROM ouvrage  WHERE CodeLivre = @codeLivre";
                            using (MySqlCommand command = new MySqlCommand(query, connection))
                            {
                                command.Parameters.AddWithValue("@codeLivre", codeLivre);

                                int verifier = command.ExecuteNonQuery();
                                if (verifier > 0)
                                {
                                    AfficherLivres();
                                    EffaceDetailLivre();

                                    MessageBox.Show("Un livre est supprimé avec succés.", "Succés", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void add_livre_info_Click(object sender, EventArgs e)
        {
            Form modalBackground = new Form();
            using (AddLivre add = new AddLivre())
            {
                Accueil es = new Accueil();
                modalBackground.StartPosition = FormStartPosition.CenterScreen;
                modalBackground.FormBorderStyle = FormBorderStyle.None;
                modalBackground.Opacity = 0.3d;
                modalBackground.BackColor = Color.Black;
                modalBackground.Size = es.Size;
                modalBackground.Location = es.Location;
                modalBackground.ShowInTaskbar = false;
                modalBackground.Show();
                add.Owner = modalBackground;

                BookX = es.Location.X;
                BookY = es.Location.Y;
                add.ShowDialog();
                modalBackground.Dispose();

            }
        }

        private void categorie_livre_info_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();
            Color couleuText = Color.FromArgb(191, 115, 48);
            Color couleurFond = Color.White;

            string text = categorie_livre_info.Items[e.Index].ToString();

            using (SolidBrush brush = new SolidBrush(couleurFond)) e.Graphics.FillRectangle(brush, e.Bounds);

            using (SolidBrush brushText = new SolidBrush(couleuText)) e.Graphics.DrawString(text, e.Font, brushText, e.Bounds);

            e.DrawFocusRectangle();

        }

        private void statut_livre_info_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();
            Color couleuText = Color.FromArgb(191, 115, 48);
            Color couleurFond = Color.White;

            string text = emplacement.Items[e.Index].ToString();

            using (SolidBrush brush = new SolidBrush(couleurFond)) e.Graphics.FillRectangle(brush, e.Bounds);

            using (SolidBrush brushText = new SolidBrush(couleuText)) e.Graphics.DrawString(text, e.Font, brushText, e.Bounds);

            e.DrawFocusRectangle();

        }

        private void filtreLivre()
        {
            string recherche = TextRecherche.Text;
            string select = filtre_cat.SelectedItem.ToString();
            string stat = filtre_statut.SelectedItem.ToString();
            int x = 0;
            int z = 0;
            if (!tab.Contains(select)) return;
            if (!tab2.Contains(stat)) return;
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


            foreach (var livre in flowLayoutPanel1.Controls.OfType<boxlivre>())
            {
                flowLayoutPanel1.BackColor = Color.FromArgb(240, 240, 240);
                livre.Visible = true;
            }
            foreach (var livre in flowLayoutPanel1.Controls.OfType<boxlivre>())
            {

                if (!string.IsNullOrWhiteSpace(livre.TitreCaher))
                {
                    x++;
                    bool mot = string.IsNullOrWhiteSpace(recherche) || livre.TitreCaher.ToLower().Contains(recherche.ToLower());
                    bool filtre = string.IsNullOrEmpty(select) || select == "Tous" || livre.Categorie == select;
                    bool statut = string.IsNullOrEmpty(stat) || stat == "Tous" || livre.statut == stat;
                    livre.Visible = mot && filtre && statut;

                    EffaceDetailLivre();
                    if (livre.Visible == false)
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

        private void TextRecherche_Enter(object sender, EventArgs e)
        {
            if (TextRecherche.Text == "Tapez pour rechercher...")
            {
                TextRecherche.Text = "";
                TextRecherche.ForeColor = Color.Black;
            }
        }


        private void ouvragePage_Load(object sender, EventArgs e)
        {
            EffaceDetailLivre();
            AfficherLivres();
            aucun.TextAlign = ContentAlignment.MiddleCenter;
            aucun.Dock = DockStyle.Fill;
            aucun.Visible = true;
            flowLayoutPanel1.Controls.Add(aucun);
        }

        private void S3_Click(object sender, EventArgs e)
        {
            if (droitUser.roleUser == "Bibliothècaire")
            {
                MessageBox.Show("Désolé,Vous n'avez pas le droit de supprimer un livre!", "Attention!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult confirm = MessageBox.Show("Voulez-vous Vraiment supprimer Tous les livres ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection connection = dbconnection.GetConnection())
                    {
                        if (connection.State == ConnectionState.Open)
                        {
                            string query = "DELETE FROM ouvrage ";
                            using (MySqlCommand command = new MySqlCommand(query, connection))
                            {
                                int verifier = command.ExecuteNonQuery();
                                if (verifier > 0)
                                {
                                    AfficherLivres();
                                    EffaceDetailLivre();
                                    MessageBox.Show(" Livres supprimés avec succés.", "Succés", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void ouvragePage_MouseEnter(object sender, EventArgs e)
        {

        }

        private void S1_MouseEnter(object sender, EventArgs e)
        {
            S1.BackColor = Color.FromArgb(191, 115, 48);
            S2.ForeColor = Color.White;
        }

        private void S1_MouseLeave(object sender, EventArgs e)
        {
            S2.ForeColor = Color.Black;
            S1.BackColor = Color.White;
        }

        private void A4_MouseEnter(object sender, EventArgs e)
        {
            A1.ForeColor = Color.White;
            A3.BackColor = Color.FromArgb(191, 115, 48);
        }

        private void A4_MouseLeave(object sender, EventArgs e)
        {
            A1.ForeColor = Color.Black;
            A3.BackColor = Color.White;
        }



        private void R1_Click(object sender, EventArgs e)
        {
            string statu = statut_livre_info.Text;
            if (statu == "Occupé")
            {
                MessageBox.Show("Désolé, le livre que vous avez choisi est occupé! Veuillez selectionner autre livre à emprunter.", "Attention!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(code_livre_info.Text))
            {
                MessageBox.Show("Veuillez sélectionner un livre à emprunter.", "Attention!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string code = IDLivre;
            string titre = titre_livre_info.Text.Trim();
            string auteur = Auteur_livre_info.Text.Trim();
            DateTime daty = DateTime.Parse(datePub_livre_info.Text);
            string sarikely = sary;

            EmprunteForm emp = new(code, titre, auteur, daty, sarikely);
            emp.Show();
        }



        private void R1_MouseEnter(object sender, EventArgs e)
        {
            R1.BackColor = Color.FromArgb(161, 97, 40);
        }

        private void R1_MouseLeave(object sender, EventArgs e)
        {
            R1.BackColor = Color.FromArgb(191, 115, 48);
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void border1_Click(object sender, EventArgs e)
        {
            string statu = statut_livre_info.Text;
            if (statu == "Occupé")
            {
                MessageBox.Show("Désolé, le livre que vous avez choisi est occupé! Veuillez selectionner autre livre à emprunter.", "Attention!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(code_livre_info.Text))
            {
                MessageBox.Show("Veuillez sélectionner un livre à emprunter.", "Attention!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string code = IDLivre;
            string titre = titre_livre_info.Text.Trim();
            string auteur = Auteur_livre_info.Text.Trim();
            DateTime daty = DateTime.Parse(datePub_livre_info.Text);
            string sarikely = sary;

            Form modalBackground = new Form();
            using (EmprunteForm emp = new(code, titre, auteur, daty, sarikely))
            {
                Accueil es = new Accueil();
                modalBackground.StartPosition = FormStartPosition.CenterScreen;
                modalBackground.FormBorderStyle = FormBorderStyle.None;
                modalBackground.Opacity = 0.3d;
                modalBackground.BackColor = Color.Black;
                modalBackground.Size = es.Size;
                modalBackground.Location = es.Location;
                modalBackground.ShowInTaskbar = false;
                modalBackground.Show();
                emp.Owner = modalBackground;

                BookX = es.Location.X;
                BookY = es.Location.Y;
                emp.ShowDialog();
                modalBackground.Dispose();

            }
        }

        private void LivrePage_Load(object sender, EventArgs e)
        {

        }

        private void cherche_Click(object sender, EventArgs e)
        {
            filtreLivre();
        }

        private void cherche_MouseEnter(object sender, EventArgs e)
        {
            cherche.BackColor = Color.FromArgb(230,230,230);
        }

        private void cherche_MouseLeave(object sender, EventArgs e)
        {
            cherche.BackColor = Color.FromArgb(250, 250, 250);
        }
    }

}
