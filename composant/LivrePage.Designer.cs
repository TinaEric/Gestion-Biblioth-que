namespace GestionBibliotheque.composant
{
    partial class LivrePage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LivrePage));
            flowLayoutPanel1 = new FlowLayoutPanel();
            vide = new Panel();
            aucun = new Label();
            border2 = new border();
            border1 = new border();
            R1 = new Panel();
            R3 = new Label();
            R2 = new PictureBox();
            border3 = new border();
            label1 = new Label();
            btn_supp_info = new Button();
            TextRecherche = new TextBox();
            btn_modifier_info = new Button();
            S1 = new Panel();
            S2 = new Label();
            S3 = new PictureBox();
            label12 = new Label();
            filtre_cat = new ComboBox();
            code_livre_info = new TextBox();
            A3 = new Panel();
            A1 = new Label();
            A2 = new PictureBox();
            label13 = new Label();
            titre_livre_info = new TextBox();
            image_livre_info = new PictureBox();
            label3 = new Label();
            categorie_livre_info = new ComboBox();
            label4 = new Label();
            label10 = new Label();
            Auteur_livre_info = new TextBox();
            copie_livre_info = new TextBox();
            label6 = new Label();
            label8 = new Label();
            datePub_livre_info = new TextBox();
            border4 = new border();
            statut_livre_info = new Label();
            emplacement = new ComboBox();
            filtre_statut = new ComboBox();
            cherche = new PictureBox();
            label2 = new Label();
            label5 = new Label();
            flowLayoutPanel1.SuspendLayout();
            vide.SuspendLayout();
            R1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)R2).BeginInit();
            S1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)S3).BeginInit();
            A3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)A2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)image_livre_info).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cherche).BeginInit();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BackColor = Color.Transparent;
            flowLayoutPanel1.Controls.Add(vide);
            flowLayoutPanel1.Location = new Point(37, 77);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(359, 312);
            flowLayoutPanel1.TabIndex = 147;
            // 
            // vide
            // 
            vide.Controls.Add(aucun);
            vide.Location = new Point(3, 3);
            vide.Name = "vide";
            vide.Size = new Size(333, 267);
            vide.TabIndex = 2;
            vide.Visible = false;
            // 
            // aucun
            // 
            aucun.AutoSize = true;
            aucun.Font = new Font("Century Gothic", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            aucun.Location = new Point(129, 145);
            aucun.Name = "aucun";
            aucun.Size = new Size(148, 16);
            aucun.TabIndex = 1;
            aucun.Text = "Aucune résultat trouvé !";
            // 
            // border2
            // 
            border2.BackColor = Color.FromArgb(250, 250, 250);
            border2.Location = new Point(26, 10);
            border2.Name = "border2";
            border2.Size = new Size(382, 390);
            border2.TabIndex = 146;
            // 
            // border1
            // 
            border1.BackColor = Color.FromArgb(250, 250, 250);
            border1.Location = new Point(448, 10);
            border1.Name = "border1";
            border1.Size = new Size(389, 390);
            border1.TabIndex = 145;
            // 
            // R1
            // 
            R1.BackColor = Color.FromArgb(191, 115, 48);
            R1.Controls.Add(R3);
            R1.Controls.Add(R2);
            R1.Cursor = Cursors.Hand;
            R1.Location = new Point(566, 420);
            R1.Name = "R1";
            R1.Size = new Size(193, 26);
            R1.TabIndex = 174;
            R1.Click += border1_Click;
            // 
            // R3
            // 
            R3.AutoSize = true;
            R3.BackColor = Color.Transparent;
            R3.FlatStyle = FlatStyle.Popup;
            R3.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            R3.ForeColor = Color.White;
            R3.Location = new Point(39, 3);
            R3.Name = "R3";
            R3.Size = new Size(108, 19);
            R3.TabIndex = 1;
            R3.Text = "Commencer";
            R3.Click += border1_Click;
            // 
            // R2
            // 
            R2.Image = (Image)resources.GetObject("R2.Image");
            R2.Location = new Point(10, 2);
            R2.Name = "R2";
            R2.Size = new Size(23, 22);
            R2.SizeMode = PictureBoxSizeMode.Zoom;
            R2.TabIndex = 0;
            R2.TabStop = false;
            R2.Click += border1_Click;
            // 
            // border3
            // 
            border3.BackColor = Color.FromArgb(191, 115, 48);
            border3.Cursor = Cursors.Hand;
            border3.Location = new Point(448, 413);
            border3.Name = "border3";
            border3.Size = new Size(389, 42);
            border3.TabIndex = 171;
            border3.Click += border1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 9.75F, FontStyle.Italic);
            label1.Location = new Point(475, 238);
            label1.Name = "label1";
            label1.Size = new Size(106, 16);
            label1.TabIndex = 165;
            label1.Text = "Emplacement :";
            // 
            // btn_supp_info
            // 
            btn_supp_info.BackColor = Color.FromArgb(250, 250, 250);
            btn_supp_info.FlatAppearance.BorderColor = Color.FromArgb(161, 97, 40);
            btn_supp_info.FlatAppearance.BorderSize = 2;
            btn_supp_info.FlatStyle = FlatStyle.Flat;
            btn_supp_info.Font = new Font("Century Gothic", 9F, FontStyle.Bold);
            btn_supp_info.ForeColor = Color.FromArgb(161, 97, 40);
            btn_supp_info.Location = new Point(475, 356);
            btn_supp_info.Name = "btn_supp_info";
            btn_supp_info.Size = new Size(140, 27);
            btn_supp_info.TabIndex = 164;
            btn_supp_info.Text = "Supprimer";
            btn_supp_info.UseVisualStyleBackColor = false;
            btn_supp_info.Click += btn_supp_info_Click;
            btn_supp_info.MouseEnter += btn_supp_info_MouseEnter;
            btn_supp_info.MouseLeave += btn_supp_info_MouseLeave;
            // 
            // TextRecherche
            // 
            TextRecherche.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TextRecherche.ForeColor = Color.Gray;
            TextRecherche.Location = new Point(37, 48);
            TextRecherche.Name = "TextRecherche";
            TextRecherche.Size = new Size(314, 22);
            TextRecherche.TabIndex = 167;
            TextRecherche.Text = "Tapez pour rechercher...";
            TextRecherche.Enter += TextRecherche_Enter;
            // 
            // btn_modifier_info
            // 
            btn_modifier_info.BackColor = Color.FromArgb(250, 250, 250);
            btn_modifier_info.FlatAppearance.BorderColor = Color.FromArgb(161, 97, 40);
            btn_modifier_info.FlatAppearance.BorderSize = 2;
            btn_modifier_info.FlatStyle = FlatStyle.Flat;
            btn_modifier_info.Font = new Font("Century Gothic", 9F, FontStyle.Bold);
            btn_modifier_info.ForeColor = Color.FromArgb(161, 97, 40);
            btn_modifier_info.Location = new Point(668, 356);
            btn_modifier_info.Name = "btn_modifier_info";
            btn_modifier_info.Size = new Size(140, 27);
            btn_modifier_info.TabIndex = 163;
            btn_modifier_info.Text = "Modifier";
            btn_modifier_info.UseVisualStyleBackColor = false;
            btn_modifier_info.Click += btn_modifier_info_Click;
            btn_modifier_info.MouseEnter += btn_modifier_info_MouseEnter;
            btn_modifier_info.MouseLeave += btn_modifier_info_MouseLeave;
            // 
            // S1
            // 
            S1.BackColor = Color.FromArgb(250, 250, 250);
            S1.Controls.Add(S2);
            S1.Controls.Add(S3);
            S1.Location = new Point(250, 423);
            S1.Name = "S1";
            S1.Size = new Size(146, 27);
            S1.TabIndex = 170;
            S1.Click += S3_Click;
            S1.MouseEnter += S1_MouseEnter;
            S1.MouseLeave += S1_MouseLeave;
            // 
            // S2
            // 
            S2.AutoSize = true;
            S2.BackColor = Color.Transparent;
            S2.Font = new Font("Century Gothic", 9.75F);
            S2.Location = new Point(39, 4);
            S2.Margin = new Padding(0);
            S2.Name = "S2";
            S2.Size = new Size(103, 17);
            S2.TabIndex = 78;
            S2.Text = "Supprimer tous";
            S2.Click += S3_Click;
            S2.MouseEnter += S1_MouseEnter;
            S2.MouseLeave += S1_MouseLeave;
            // 
            // S3
            // 
            S3.BackColor = Color.Transparent;
            S3.Image = (Image)resources.GetObject("S3.Image");
            S3.Location = new Point(0, 0);
            S3.Name = "S3";
            S3.Size = new Size(36, 27);
            S3.SizeMode = PictureBoxSizeMode.Zoom;
            S3.TabIndex = 76;
            S3.TabStop = false;
            S3.Click += S3_Click;
            S3.MouseEnter += S1_MouseEnter;
            S3.MouseLeave += S1_MouseLeave;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label12.Location = new Point(534, 33);
            label12.Name = "label12";
            label12.Size = new Size(86, 18);
            label12.TabIndex = 161;
            label12.Text = "Code ISN :";
            // 
            // filtre_cat
            // 
            filtre_cat.BackColor = Color.White;
            filtre_cat.Font = new Font("Century Gothic", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            filtre_cat.FormattingEnabled = true;
            filtre_cat.Location = new Point(111, 18);
            filtre_cat.Name = "filtre_cat";
            filtre_cat.Size = new Size(116, 24);
            filtre_cat.TabIndex = 168;
            // 
            // code_livre_info
            // 
            code_livre_info.Cursor = Cursors.Hand;
            code_livre_info.Font = new Font("Century Gothic", 9.75F);
            code_livre_info.ForeColor = Color.FromArgb(161, 97, 40);
            code_livre_info.Location = new Point(493, 61);
            code_livre_info.Name = "code_livre_info";
            code_livre_info.Size = new Size(176, 23);
            code_livre_info.TabIndex = 160;
            // 
            // A3
            // 
            A3.BackColor = Color.FromArgb(250, 250, 250);
            A3.Controls.Add(A1);
            A3.Controls.Add(A2);
            A3.Location = new Point(49, 423);
            A3.Name = "A3";
            A3.Size = new Size(125, 27);
            A3.TabIndex = 169;
            A3.Click += add_livre_info_Click;
            A3.MouseEnter += A4_MouseEnter;
            A3.MouseLeave += A4_MouseLeave;
            // 
            // A1
            // 
            A1.AutoSize = true;
            A1.BackColor = Color.Transparent;
            A1.Font = new Font("Century Gothic", 9.75F);
            A1.Location = new Point(37, 4);
            A1.Name = "A1";
            A1.Size = new Size(83, 17);
            A1.TabIndex = 78;
            A1.Text = "Additionner";
            A1.Click += add_livre_info_Click;
            A1.MouseEnter += A4_MouseEnter;
            A1.MouseLeave += A4_MouseLeave;
            // 
            // A2
            // 
            A2.BackColor = Color.Transparent;
            A2.Image = (Image)resources.GetObject("A2.Image");
            A2.Location = new Point(0, 0);
            A2.Name = "A2";
            A2.Size = new Size(36, 27);
            A2.SizeMode = PictureBoxSizeMode.Zoom;
            A2.TabIndex = 76;
            A2.TabStop = false;
            A2.Click += add_livre_info_Click;
            A2.MouseEnter += A4_MouseEnter;
            A2.MouseLeave += A4_MouseLeave;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Century Gothic", 11.25F);
            label13.Location = new Point(574, 121);
            label13.Name = "label13";
            label13.Size = new Size(0, 20);
            label13.TabIndex = 159;
            // 
            // titre_livre_info
            // 
            titre_livre_info.Cursor = Cursors.Hand;
            titre_livre_info.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            titre_livre_info.ForeColor = Color.FromArgb(161, 97, 40);
            titre_livre_info.Location = new Point(574, 129);
            titre_livre_info.Name = "titre_livre_info";
            titre_livre_info.Size = new Size(234, 23);
            titre_livre_info.TabIndex = 148;
            // 
            // image_livre_info
            // 
            image_livre_info.BackColor = SystemColors.AppWorkspace;
            image_livre_info.BackgroundImage = Properties.Resources._17463796444371;
            image_livre_info.BackgroundImageLayout = ImageLayout.Center;
            image_livre_info.Cursor = Cursors.Hand;
            image_livre_info.Location = new Point(710, 24);
            image_livre_info.Name = "image_livre_info";
            image_livre_info.Size = new Size(98, 86);
            image_livre_info.SizeMode = PictureBoxSizeMode.Zoom;
            image_livre_info.TabIndex = 158;
            image_livre_info.TabStop = false;
            image_livre_info.Click += image_livre_info_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 9.75F, FontStyle.Italic);
            label3.Location = new Point(475, 132);
            label3.Name = "label3";
            label3.Size = new Size(40, 16);
            label3.TabIndex = 149;
            label3.Text = "Titre :";
            // 
            // categorie_livre_info
            // 
            categorie_livre_info.DrawMode = DrawMode.OwnerDrawFixed;
            categorie_livre_info.DropDownStyle = ComboBoxStyle.DropDownList;
            categorie_livre_info.FlatStyle = FlatStyle.System;
            categorie_livre_info.Font = new Font("Century Gothic", 8.25F);
            categorie_livre_info.ForeColor = Color.FromArgb(161, 97, 40);
            categorie_livre_info.FormattingEnabled = true;
            categorie_livre_info.Location = new Point(574, 201);
            categorie_livre_info.Name = "categorie_livre_info";
            categorie_livre_info.Size = new Size(234, 22);
            categorie_livre_info.TabIndex = 157;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(475, 204);
            label4.Name = "label4";
            label4.Size = new Size(75, 16);
            label4.TabIndex = 150;
            label4.Text = "Categorie :";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Century Gothic", 9.75F, FontStyle.Italic);
            label10.Location = new Point(475, 312);
            label10.Name = "label10";
            label10.Size = new Size(154, 16);
            label10.TabIndex = 156;
            label10.Text = "Nombre d'Exemplaire :";
            // 
            // Auteur_livre_info
            // 
            Auteur_livre_info.Cursor = Cursors.Hand;
            Auteur_livre_info.Font = new Font("Century Gothic", 9.75F);
            Auteur_livre_info.ForeColor = Color.FromArgb(161, 97, 40);
            Auteur_livre_info.Location = new Point(574, 165);
            Auteur_livre_info.Name = "Auteur_livre_info";
            Auteur_livre_info.Size = new Size(234, 23);
            Auteur_livre_info.TabIndex = 151;
            // 
            // copie_livre_info
            // 
            copie_livre_info.Cursor = Cursors.Hand;
            copie_livre_info.Font = new Font("Century Gothic", 9.75F);
            copie_livre_info.ForeColor = Color.FromArgb(161, 97, 40);
            copie_livre_info.Location = new Point(643, 305);
            copie_livre_info.Name = "copie_livre_info";
            copie_livre_info.Size = new Size(165, 23);
            copie_livre_info.TabIndex = 155;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 9.75F, FontStyle.Italic);
            label6.Location = new Point(475, 170);
            label6.Name = "label6";
            label6.Size = new Size(58, 16);
            label6.TabIndex = 152;
            label6.Text = "Auteur :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Century Gothic", 9.75F, FontStyle.Italic);
            label8.Location = new Point(475, 273);
            label8.Name = "label8";
            label8.Size = new Size(145, 16);
            label8.TabIndex = 154;
            label8.Text = "Date de Publication :";
            // 
            // datePub_livre_info
            // 
            datePub_livre_info.Cursor = Cursors.Hand;
            datePub_livre_info.Font = new Font("Century Gothic", 9.75F);
            datePub_livre_info.ForeColor = Color.FromArgb(161, 97, 40);
            datePub_livre_info.Location = new Point(643, 269);
            datePub_livre_info.Name = "datePub_livre_info";
            datePub_livre_info.Size = new Size(165, 23);
            datePub_livre_info.TabIndex = 153;
            // 
            // border4
            // 
            border4.BackColor = Color.FromArgb(250, 250, 250);
            border4.Location = new Point(26, 413);
            border4.Name = "border4";
            border4.Size = new Size(382, 42);
            border4.TabIndex = 175;
            // 
            // statut_livre_info
            // 
            statut_livre_info.AutoSize = true;
            statut_livre_info.Font = new Font("Eras Demi ITC", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            statut_livre_info.ForeColor = Color.Green;
            statut_livre_info.Location = new Point(561, 91);
            statut_livre_info.Name = "statut_livre_info";
            statut_livre_info.Size = new Size(39, 15);
            statut_livre_info.TabIndex = 176;
            statut_livre_info.Text = "statut";
            // 
            // emplacement
            // 
            emplacement.DrawMode = DrawMode.OwnerDrawFixed;
            emplacement.DropDownStyle = ComboBoxStyle.DropDownList;
            emplacement.FlatStyle = FlatStyle.System;
            emplacement.Font = new Font("Century Gothic", 8.25F);
            emplacement.ForeColor = Color.FromArgb(161, 97, 40);
            emplacement.FormattingEnabled = true;
            emplacement.Location = new Point(643, 236);
            emplacement.Name = "emplacement";
            emplacement.Size = new Size(165, 22);
            emplacement.TabIndex = 177;
            // 
            // filtre_statut
            // 
            filtre_statut.BackColor = Color.White;
            filtre_statut.Font = new Font("Century Gothic", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            filtre_statut.FormattingEnabled = true;
            filtre_statut.Location = new Point(302, 18);
            filtre_statut.Name = "filtre_statut";
            filtre_statut.Size = new Size(93, 24);
            filtre_statut.TabIndex = 181;
            // 
            // cherche
            // 
            cherche.BackColor = Color.FromArgb(250, 250, 250);
            cherche.Image = Properties.Resources.chercher;
            cherche.Location = new Point(357, 48);
            cherche.Name = "cherche";
            cherche.Size = new Size(39, 23);
            cherche.SizeMode = PictureBoxSizeMode.Zoom;
            cherche.TabIndex = 182;
            cherche.TabStop = false;
            cherche.Click += cherche_Click;
            cherche.MouseEnter += cherche_MouseEnter;
            cherche.MouseLeave += cherche_MouseLeave;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(250, 250, 250);
            label2.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(252, 21);
            label2.Name = "label2";
            label2.Size = new Size(51, 17);
            label2.TabIndex = 183;
            label2.Text = "Statut :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.FromArgb(250, 250, 250);
            label5.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(38, 21);
            label5.Name = "label5";
            label5.Size = new Size(74, 17);
            label5.TabIndex = 184;
            label5.Text = "categorie :";
            // 
            // LivrePage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(filtre_cat);
            Controls.Add(filtre_statut);
            Controls.Add(label5);
            Controls.Add(label2);
            Controls.Add(cherche);
            Controls.Add(emplacement);
            Controls.Add(statut_livre_info);
            Controls.Add(S1);
            Controls.Add(A3);
            Controls.Add(border4);
            Controls.Add(R1);
            Controls.Add(border3);
            Controls.Add(label1);
            Controls.Add(btn_supp_info);
            Controls.Add(TextRecherche);
            Controls.Add(btn_modifier_info);
            Controls.Add(label12);
            Controls.Add(code_livre_info);
            Controls.Add(label13);
            Controls.Add(titre_livre_info);
            Controls.Add(image_livre_info);
            Controls.Add(label3);
            Controls.Add(categorie_livre_info);
            Controls.Add(label4);
            Controls.Add(label10);
            Controls.Add(Auteur_livre_info);
            Controls.Add(copie_livre_info);
            Controls.Add(label6);
            Controls.Add(label8);
            Controls.Add(datePub_livre_info);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(border2);
            Controls.Add(border1);
            Name = "LivrePage";
            Size = new Size(862, 466);
            Load += LivrePage_Load;
            flowLayoutPanel1.ResumeLayout(false);
            vide.ResumeLayout(false);
            vide.PerformLayout();
            R1.ResumeLayout(false);
            R1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)R2).EndInit();
            S1.ResumeLayout(false);
            S1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)S3).EndInit();
            A3.ResumeLayout(false);
            A3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)A2).EndInit();
            ((System.ComponentModel.ISupportInitialize)image_livre_info).EndInit();
            ((System.ComponentModel.ISupportInitialize)cherche).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel vide;
        private Label aucun;
        private border border2;
        private border border1;
        private Panel S1;
        private Label S2;
        private PictureBox S3;
        private Panel R1;
        private Label R3;
        private PictureBox R2;
        private border border3;
        private Label label1;
        private Button btn_supp_info;
        private TextBox TextRecherche;
        private Button btn_modifier_info;
        private Label label12;
        private ComboBox filtre_cat;
        public TextBox code_livre_info;
        private Panel A3;
        private Label A1;
        private PictureBox A2;
        private Label label13;
        public TextBox titre_livre_info;
        public PictureBox image_livre_info;
        private Label label3;
        public ComboBox categorie_livre_info;
        private Label label4;
        private Label label10;
        public TextBox Auteur_livre_info;
        public TextBox copie_livre_info;
        private Label label6;
        private Label label8;
        public TextBox datePub_livre_info;
        private border border4;
        private Label statut_livre_info;
        public ComboBox emplacement;
        private ComboBox filtre_statut;
        private PictureBox cherche;
        private Label label2;
        private Label label5;
    }
}
