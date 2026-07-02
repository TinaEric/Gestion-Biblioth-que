namespace GestionBibliotheque
{
    partial class ouvrage
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary> 
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ouvrage));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            titre_livre = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            Auteur_livre = new TextBox();
            label8 = new Label();
            datePub_livre = new TextBox();
            label9 = new Label();
            label10 = new Label();
            capie_livre = new TextBox();
            label11 = new Label();
            categorie_livre = new ComboBox();
            image_livre = new PictureBox();
            label12 = new Label();
            code_isn = new TextBox();
            label13 = new Label();
            panel1 = new Panel();
            Btn_annuler_livre = new Button();
            btn_ajout_livre = new Button();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            btn_affiche_livre = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)image_livre).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(427, 82);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(400, 254);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(295, 19);
            label1.Name = "label1";
            label1.Size = new Size(256, 23);
            label1.TabIndex = 1;
            label1.Text = "Ajouter d'un Nouveau Livre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 11.25F);
            label2.Location = new Point(128, 199);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 2;
            // 
            // titre_livre
            // 
            titre_livre.Font = new Font("Century Gothic", 11.25F);
            titre_livre.Location = new Point(159, 197);
            titre_livre.Name = "titre_livre";
            titre_livre.Size = new Size(215, 26);
            titre_livre.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 11.25F);
            label3.Location = new Point(50, 197);
            label3.Name = "label3";
            label3.Size = new Size(45, 20);
            label3.TabIndex = 4;
            label3.Text = "Titre :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 11.25F);
            label4.Location = new Point(50, 238);
            label4.Name = "label4";
            label4.Size = new Size(92, 20);
            label4.TabIndex = 7;
            label4.Text = "Categorie :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 11.25F);
            label5.Location = new Point(128, 233);
            label5.Name = "label5";
            label5.Size = new Size(0, 20);
            label5.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 11.25F);
            label6.Location = new Point(50, 286);
            label6.Name = "label6";
            label6.Size = new Size(66, 20);
            label6.TabIndex = 10;
            label6.Text = "Auteur :";
            // 
            // Auteur_livre
            // 
            Auteur_livre.Font = new Font("Century Gothic", 11.25F);
            Auteur_livre.Location = new Point(159, 286);
            Auteur_livre.Name = "Auteur_livre";
            Auteur_livre.Size = new Size(215, 26);
            Auteur_livre.TabIndex = 9;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Century Gothic", 11.25F);
            label8.Location = new Point(50, 329);
            label8.Name = "label8";
            label8.Size = new Size(162, 20);
            label8.TabIndex = 13;
            label8.Text = "Date de Publication :";
            // 
            // datePub_livre
            // 
            datePub_livre.Font = new Font("Century Gothic", 11.25F);
            datePub_livre.Location = new Point(240, 332);
            datePub_livre.Name = "datePub_livre";
            datePub_livre.Size = new Size(134, 26);
            datePub_livre.TabIndex = 12;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Century Gothic", 11.25F);
            label9.Location = new Point(128, 330);
            label9.Name = "label9";
            label9.Size = new Size(0, 20);
            label9.TabIndex = 11;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Century Gothic", 11.25F);
            label10.Location = new Point(50, 371);
            label10.Name = "label10";
            label10.Size = new Size(172, 20);
            label10.TabIndex = 16;
            label10.Text = "Nombre d'Exemplaire :";
            // 
            // capie_livre
            // 
            capie_livre.Font = new Font("Century Gothic", 11.25F);
            capie_livre.Location = new Point(240, 375);
            capie_livre.Name = "capie_livre";
            capie_livre.Size = new Size(134, 26);
            capie_livre.TabIndex = 15;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Century Gothic", 11.25F);
            label11.Location = new Point(128, 372);
            label11.Name = "label11";
            label11.Size = new Size(0, 20);
            label11.TabIndex = 14;
            // 
            // categorie_livre
            // 
            categorie_livre.FlatStyle = FlatStyle.Flat;
            categorie_livre.Font = new Font("Century Gothic", 11.25F);
            categorie_livre.FormattingEnabled = true;
            categorie_livre.Location = new Point(159, 235);
            categorie_livre.Name = "categorie_livre";
            categorie_livre.Size = new Size(215, 28);
            categorie_livre.TabIndex = 18;
            // 
            // image_livre
            // 
            image_livre.BackColor = SystemColors.AppWorkspace;
            image_livre.BackgroundImage = Properties.Resources.login_arrow_symbol_entering_back_into_a_square_icon_icons_com_73221_picsay;
            image_livre.BackgroundImageLayout = ImageLayout.Center;
            image_livre.Location = new Point(274, 82);
            image_livre.Name = "image_livre";
            image_livre.Size = new Size(100, 100);
            image_livre.TabIndex = 19;
            image_livre.TabStop = false;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(106, 106);
            label12.Name = "label12";
            label12.Size = new Size(85, 18);
            label12.TabIndex = 22;
            label12.Text = "Code ISN :";
            // 
            // code_isn
            // 
            code_isn.Font = new Font("Century Gothic", 11.25F);
            code_isn.Location = new Point(50, 137);
            code_isn.Name = "code_isn";
            code_isn.Size = new Size(192, 26);
            code_isn.TabIndex = 21;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Century Gothic", 11.25F);
            label13.Location = new Point(128, 159);
            label13.Name = "label13";
            label13.Size = new Size(0, 20);
            label13.TabIndex = 20;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDarkDark;
            panel1.Location = new Point(31, 85);
            panel1.Name = "panel1";
            panel1.Size = new Size(1, 307);
            panel1.TabIndex = 23;
            // 
            // Btn_annuler_livre
            // 
            Btn_annuler_livre.BackColor = Color.FromArgb(191, 115, 48);
            Btn_annuler_livre.FlatAppearance.BorderSize = 0;
            Btn_annuler_livre.FlatAppearance.MouseDownBackColor = Color.FromArgb(161, 97, 40);
            Btn_annuler_livre.FlatAppearance.MouseOverBackColor = Color.FromArgb(161, 97, 40);
            Btn_annuler_livre.FlatStyle = FlatStyle.Flat;
            Btn_annuler_livre.Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Btn_annuler_livre.ForeColor = Color.White;
            Btn_annuler_livre.Location = new Point(427, 356);
            Btn_annuler_livre.Name = "Btn_annuler_livre";
            Btn_annuler_livre.Size = new Size(191, 38);
            Btn_annuler_livre.TabIndex = 24;
            Btn_annuler_livre.Text = "Annuler";
            Btn_annuler_livre.UseVisualStyleBackColor = false;
            Btn_annuler_livre.Click += Btn_annuler_livre_Click;
            // 
            // btn_ajout_livre
            // 
            btn_ajout_livre.BackColor = Color.FromArgb(191, 115, 48);
            btn_ajout_livre.FlatAppearance.BorderSize = 0;
            btn_ajout_livre.FlatAppearance.MouseDownBackColor = Color.FromArgb(161, 97, 40);
            btn_ajout_livre.FlatAppearance.MouseOverBackColor = Color.FromArgb(161, 97, 40);
            btn_ajout_livre.FlatStyle = FlatStyle.Flat;
            btn_ajout_livre.Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_ajout_livre.ForeColor = Color.White;
            btn_ajout_livre.Location = new Point(636, 356);
            btn_ajout_livre.Name = "btn_ajout_livre";
            btn_ajout_livre.Size = new Size(191, 38);
            btn_ajout_livre.TabIndex = 27;
            btn_ajout_livre.Text = "Ajouter livre";
            btn_ajout_livre.UseVisualStyleBackColor = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackgroundImage = Properties.Resources.a_cpng;
            pictureBox4.Location = new Point(773, 4);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(84, 63);
            pictureBox4.TabIndex = 28;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackgroundImage = Properties.Resources.a_cpng;
            pictureBox3.Location = new Point(3, 4);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(84, 63);
            pictureBox3.TabIndex = 29;
            pictureBox3.TabStop = false;
            // 
            // btn_affiche_livre
            // 
            btn_affiche_livre.FlatAppearance.BorderSize = 0;
            btn_affiche_livre.FlatStyle = FlatStyle.Flat;
            btn_affiche_livre.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_affiche_livre.Image = Properties.Resources.star1;
            btn_affiche_livre.ImageAlign = ContentAlignment.MiddleLeft;
            btn_affiche_livre.Location = new Point(317, 410);
            btn_affiche_livre.Name = "btn_affiche_livre";
            btn_affiche_livre.Size = new Size(168, 32);
            btn_affiche_livre.TabIndex = 31;
            btn_affiche_livre.Text = "Voir les livres existants";
            btn_affiche_livre.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn_affiche_livre.UseVisualStyleBackColor = true;
            // 
            // ouvrage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btn_affiche_livre);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox4);
            Controls.Add(btn_ajout_livre);
            Controls.Add(Btn_annuler_livre);
            Controls.Add(panel1);
            Controls.Add(label12);
            Controls.Add(code_isn);
            Controls.Add(label13);
            Controls.Add(image_livre);
            Controls.Add(categorie_livre);
            Controls.Add(label10);
            Controls.Add(capie_livre);
            Controls.Add(label11);
            Controls.Add(label8);
            Controls.Add(datePub_livre);
            Controls.Add(label9);
            Controls.Add(label6);
            Controls.Add(Auteur_livre);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(titre_livre);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "ouvrage";
            Size = new Size(862, 467);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)image_livre).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private TextBox titre_livre;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox Auteur_livre;
        private Label label8;
        private TextBox datePub_livre;
        private Label label9;
        private Label label10;
        private TextBox capie_livre;
        private Label label11;
        private ComboBox categorie_livre;
        private PictureBox image_livre;
        private Label label12;
        private TextBox code_isn;
        private Label label13;
        private Panel panel1;
        private Button Btn_annuler_livre;
        private Button btn_ajout_livre;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private Button btn_affiche_livre;
    }
}
