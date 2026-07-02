namespace GestionBibliotheque.composant
{
    partial class ouvragePage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ouvragePage));
            flowLayoutPanel1 = new FlowLayoutPanel();
            aucun = new Label();
            label1 = new Label();
            btn_supp_info = new Button();
            btn_modifier_info = new Button();
            panel1 = new Panel();
            label12 = new Label();
            code_livre_info = new TextBox();
            label13 = new Label();
            image_livre_info = new PictureBox();
            categorie_livre_info = new ComboBox();
            label10 = new Label();
            copie_livre_info = new TextBox();
            label8 = new Label();
            datePub_livre_info = new TextBox();
            label6 = new Label();
            Auteur_livre_info = new TextBox();
            label4 = new Label();
            label3 = new Label();
            titre_livre_info = new TextBox();
            statut_livre_info = new ComboBox();
            TextRecherche = new TextBox();
            filtre_cat = new ComboBox();
            A2 = new PictureBox();
            A3 = new Panel();
            A1 = new Label();
            S1 = new Panel();
            S2 = new Label();
            S3 = new PictureBox();
            border1 = new border();
            panel2 = new Panel();
            panel3 = new Panel();
            alert1 = new Label();
            panel7 = new Panel();
            R1 = new Panel();
            R3 = new Label();
            R2 = new PictureBox();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)image_livre_info).BeginInit();
            ((System.ComponentModel.ISupportInitialize)A2).BeginInit();
            A3.SuspendLayout();
            S1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)S3).BeginInit();
            panel3.SuspendLayout();
            R1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)R2).BeginInit();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BackColor = SystemColors.Control;
            flowLayoutPanel1.Controls.Add(aucun);
            flowLayoutPanel1.Location = new Point(29, 75);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(380, 335);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // aucun
            // 
            aucun.Dock = DockStyle.Fill;
            aucun.Font = new Font("Century Gothic", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            aucun.Location = new Point(3, 0);
            aucun.Name = "aucun";
            aucun.Size = new Size(148, 0);
            aucun.TabIndex = 0;
            aucun.Text = "Aucune résultat trouvé !";
            aucun.TextAlign = ContentAlignment.MiddleCenter;
            aucun.Visible = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 9.75F, FontStyle.Italic);
            label1.Location = new Point(483, 237);
            label1.Name = "label1";
            label1.Size = new Size(53, 16);
            label1.TabIndex = 71;
            label1.Text = "Statut :";
            // 
            // btn_supp_info
            // 
            btn_supp_info.BackColor = Color.Transparent;
            btn_supp_info.FlatAppearance.BorderColor = Color.FromArgb(161, 97, 40);
            btn_supp_info.FlatAppearance.BorderSize = 2;
            btn_supp_info.FlatStyle = FlatStyle.Flat;
            btn_supp_info.Font = new Font("Century Gothic", 9F, FontStyle.Bold);
            btn_supp_info.ForeColor = Color.FromArgb(161, 97, 40);
            btn_supp_info.Location = new Point(483, 346);
            btn_supp_info.Name = "btn_supp_info";
            btn_supp_info.Size = new Size(140, 27);
            btn_supp_info.TabIndex = 67;
            btn_supp_info.Text = "Supprimer";
            btn_supp_info.UseVisualStyleBackColor = false;
            btn_supp_info.Click += btn_supp_info_Click;
            btn_supp_info.MouseEnter += btn_supp_info_MouseEnter;
            btn_supp_info.MouseLeave += btn_supp_info_MouseLeave;
            // 
            // btn_modifier_info
            // 
            btn_modifier_info.BackColor = Color.Transparent;
            btn_modifier_info.FlatAppearance.BorderColor = Color.FromArgb(161, 97, 40);
            btn_modifier_info.FlatAppearance.BorderSize = 2;
            btn_modifier_info.FlatStyle = FlatStyle.Flat;
            btn_modifier_info.Font = new Font("Century Gothic", 9F, FontStyle.Bold);
            btn_modifier_info.ForeColor = Color.FromArgb(161, 97, 40);
            btn_modifier_info.Location = new Point(676, 346);
            btn_modifier_info.Name = "btn_modifier_info";
            btn_modifier_info.Size = new Size(140, 27);
            btn_modifier_info.TabIndex = 66;
            btn_modifier_info.Text = "Modifier";
            btn_modifier_info.UseVisualStyleBackColor = false;
            btn_modifier_info.Click += btn_modifier_info_Click;
            btn_modifier_info.MouseEnter += btn_modifier_info_MouseEnter;
            btn_modifier_info.MouseLeave += btn_modifier_info_MouseLeave;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDarkDark;
            panel1.Location = new Point(443, 38);
            panel1.Name = "panel1";
            panel1.Size = new Size(1, 375);
            panel1.TabIndex = 65;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label12.Location = new Point(557, 60);
            label12.Name = "label12";
            label12.Size = new Size(86, 18);
            label12.TabIndex = 64;
            label12.Text = "Code ISN :";
            // 
            // code_livre_info
            // 
            code_livre_info.Cursor = Cursors.Hand;
            code_livre_info.Font = new Font("Century Gothic", 9.75F);
            code_livre_info.ForeColor = Color.FromArgb(161, 97, 40);
            code_livre_info.Location = new Point(483, 86);
            code_livre_info.Name = "code_livre_info";
            code_livre_info.Size = new Size(176, 23);
            code_livre_info.TabIndex = 63;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Century Gothic", 11.25F);
            label13.Location = new Point(582, 120);
            label13.Name = "label13";
            label13.Size = new Size(0, 20);
            label13.TabIndex = 62;
            // 
            // image_livre_info
            // 
            image_livre_info.BackColor = SystemColors.AppWorkspace;
            image_livre_info.BackgroundImage = Properties.Resources._17463796444371;
            image_livre_info.BackgroundImageLayout = ImageLayout.Center;
            image_livre_info.Cursor = Cursors.Hand;
            image_livre_info.Location = new Point(728, 30);
            image_livre_info.Name = "image_livre_info";
            image_livre_info.Size = new Size(88, 81);
            image_livre_info.SizeMode = PictureBoxSizeMode.Zoom;
            image_livre_info.TabIndex = 61;
            image_livre_info.TabStop = false;
            image_livre_info.Click += image_livre_info_Click;
            // 
            // categorie_livre_info
            // 
            categorie_livre_info.DrawMode = DrawMode.OwnerDrawFixed;
            categorie_livre_info.DropDownStyle = ComboBoxStyle.DropDownList;
            categorie_livre_info.FlatStyle = FlatStyle.System;
            categorie_livre_info.Font = new Font("Century Gothic", 8.25F);
            categorie_livre_info.ForeColor = Color.FromArgb(161, 97, 40);
            categorie_livre_info.FormattingEnabled = true;
            categorie_livre_info.Location = new Point(582, 200);
            categorie_livre_info.Name = "categorie_livre_info";
            categorie_livre_info.Size = new Size(234, 22);
            categorie_livre_info.TabIndex = 60;
            categorie_livre_info.DrawItem += categorie_livre_info_DrawItem;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Century Gothic", 9.75F, FontStyle.Italic);
            label10.Location = new Point(483, 308);
            label10.Name = "label10";
            label10.Size = new Size(154, 16);
            label10.TabIndex = 59;
            label10.Text = "Nombre d'Exemplaire :";
            // 
            // copie_livre_info
            // 
            copie_livre_info.Cursor = Cursors.Hand;
            copie_livre_info.Font = new Font("Century Gothic", 9.75F);
            copie_livre_info.ForeColor = Color.FromArgb(161, 97, 40);
            copie_livre_info.Location = new Point(676, 301);
            copie_livre_info.Name = "copie_livre_info";
            copie_livre_info.Size = new Size(140, 23);
            copie_livre_info.TabIndex = 58;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Century Gothic", 9.75F, FontStyle.Italic);
            label8.Location = new Point(483, 272);
            label8.Name = "label8";
            label8.Size = new Size(145, 16);
            label8.TabIndex = 57;
            label8.Text = "Date de Publication :";
            // 
            // datePub_livre_info
            // 
            datePub_livre_info.Cursor = Cursors.Hand;
            datePub_livre_info.Font = new Font("Century Gothic", 9.75F);
            datePub_livre_info.ForeColor = Color.FromArgb(161, 97, 40);
            datePub_livre_info.Location = new Point(676, 268);
            datePub_livre_info.Name = "datePub_livre_info";
            datePub_livre_info.Size = new Size(140, 23);
            datePub_livre_info.TabIndex = 56;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 9.75F, FontStyle.Italic);
            label6.Location = new Point(483, 169);
            label6.Name = "label6";
            label6.Size = new Size(58, 16);
            label6.TabIndex = 55;
            label6.Text = "Auteur :";
            // 
            // Auteur_livre_info
            // 
            Auteur_livre_info.Cursor = Cursors.Hand;
            Auteur_livre_info.Font = new Font("Century Gothic", 9.75F);
            Auteur_livre_info.ForeColor = Color.FromArgb(161, 97, 40);
            Auteur_livre_info.Location = new Point(582, 164);
            Auteur_livre_info.Name = "Auteur_livre_info";
            Auteur_livre_info.Size = new Size(234, 23);
            Auteur_livre_info.TabIndex = 54;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(483, 203);
            label4.Name = "label4";
            label4.Size = new Size(75, 16);
            label4.TabIndex = 53;
            label4.Text = "Categorie :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 9.75F, FontStyle.Italic);
            label3.Location = new Point(483, 131);
            label3.Name = "label3";
            label3.Size = new Size(40, 16);
            label3.TabIndex = 51;
            label3.Text = "Titre :";
            // 
            // titre_livre_info
            // 
            titre_livre_info.Cursor = Cursors.Hand;
            titre_livre_info.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            titre_livre_info.ForeColor = Color.FromArgb(161, 97, 40);
            titre_livre_info.Location = new Point(582, 128);
            titre_livre_info.Name = "titre_livre_info";
            titre_livre_info.Size = new Size(234, 23);
            titre_livre_info.TabIndex = 50;
            // 
            // statut_livre_info
            // 
            statut_livre_info.DrawMode = DrawMode.OwnerDrawFixed;
            statut_livre_info.DropDownStyle = ComboBoxStyle.DropDownList;
            statut_livre_info.FlatStyle = FlatStyle.System;
            statut_livre_info.Font = new Font("Century Gothic", 8.25F);
            statut_livre_info.ForeColor = Color.FromArgb(161, 97, 40);
            statut_livre_info.FormattingEnabled = true;
            statut_livre_info.Location = new Point(582, 234);
            statut_livre_info.Name = "statut_livre_info";
            statut_livre_info.Size = new Size(234, 22);
            statut_livre_info.TabIndex = 72;
            statut_livre_info.DrawItem += statut_livre_info_DrawItem;
            // 
            // TextRecherche
            // 
            TextRecherche.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TextRecherche.ForeColor = Color.Gray;
            TextRecherche.Location = new Point(29, 35);
            TextRecherche.Name = "TextRecherche";
            TextRecherche.Size = new Size(249, 22);
            TextRecherche.TabIndex = 73;
            TextRecherche.Text = "Tapez pour rechercher...";
            TextRecherche.Enter += TextRecherche_Enter;
            // 
            // filtre_cat
            // 
            filtre_cat.BackColor = Color.White;
            filtre_cat.Font = new Font("Century Gothic", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            filtre_cat.FormattingEnabled = true;
            filtre_cat.Location = new Point(284, 35);
            filtre_cat.Name = "filtre_cat";
            filtre_cat.Size = new Size(125, 24);
            filtre_cat.TabIndex = 74;
            filtre_cat.SelectedIndexChanged += filtre_cat_SelectedIndexChanged;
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
            // A3
            // 
            A3.Controls.Add(A1);
            A3.Controls.Add(A2);
            A3.Location = new Point(34, 423);
            A3.Name = "A3";
            A3.Size = new Size(125, 27);
            A3.TabIndex = 77;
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
            // S1
            // 
            S1.Controls.Add(S2);
            S1.Controls.Add(S3);
            S1.Location = new Point(260, 423);
            S1.Name = "S1";
            S1.Size = new Size(146, 27);
            S1.TabIndex = 79;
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
            // border1
            // 
            border1.BackColor = Color.FromArgb(191, 115, 48);
            border1.Location = new Point(483, 413);
            border1.Name = "border1";
            border1.Size = new Size(333, 36);
            border1.TabIndex = 80;
            border1.Click += border1_Click;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ControlDarkDark;
            panel2.Location = new Point(103, 414);
            panel2.Name = "panel2";
            panel2.Size = new Size(225, 1);
            panel2.TabIndex = 81;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.Control;
            panel3.Controls.Add(alert1);
            panel3.Controls.Add(panel7);
            panel3.Controls.Add(R1);
            panel3.Controls.Add(flowLayoutPanel1);
            panel3.Controls.Add(border1);
            panel3.Controls.Add(statut_livre_info);
            panel3.Controls.Add(panel2);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(panel1);
            panel3.Controls.Add(btn_supp_info);
            panel3.Controls.Add(TextRecherche);
            panel3.Controls.Add(btn_modifier_info);
            panel3.Controls.Add(S1);
            panel3.Controls.Add(label12);
            panel3.Controls.Add(filtre_cat);
            panel3.Controls.Add(code_livre_info);
            panel3.Controls.Add(A3);
            panel3.Controls.Add(label13);
            panel3.Controls.Add(titre_livre_info);
            panel3.Controls.Add(image_livre_info);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(categorie_livre_info);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label10);
            panel3.Controls.Add(Auteur_livre_info);
            panel3.Controls.Add(copie_livre_info);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(datePub_livre_info);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(862, 466);
            panel3.TabIndex = 82;
            panel3.Paint += panel3_Paint;
            // 
            // alert1
            // 
            alert1.AutoSize = true;
            alert1.BackColor = Color.Transparent;
            alert1.Font = new Font("Segoe Print", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            alert1.ForeColor = Color.Red;
            alert1.Location = new Point(301, 5);
            alert1.Name = "alert1";
            alert1.Size = new Size(234, 21);
            alert1.TabIndex = 103;
            alert1.Text = "Aucun livre chargé pour le moment !";
            alert1.Visible = false;
            // 
            // panel7
            // 
            panel7.BackColor = SystemColors.ControlDarkDark;
            panel7.Location = new Point(550, 393);
            panel7.Name = "panel7";
            panel7.Size = new Size(225, 1);
            panel7.TabIndex = 82;
            // 
            // R1
            // 
            R1.BackColor = Color.FromArgb(191, 115, 48);
            R1.Controls.Add(R3);
            R1.Controls.Add(R2);
            R1.Location = new Point(582, 418);
            R1.Name = "R1";
            R1.Size = new Size(193, 26);
            R1.TabIndex = 90;
            R1.Click += border1_Click;
            R1.MouseEnter += R1_MouseEnter;
            R1.MouseLeave += R1_MouseLeave;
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
            R3.MouseEnter += R1_MouseEnter;
            R3.MouseLeave += R1_MouseLeave;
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
            R2.MouseEnter += R1_MouseEnter;
            R2.MouseLeave += R1_MouseLeave;
            // 
            // ouvragePage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(panel3);
            Name = "ouvragePage";
            Size = new Size(862, 466);
            Load += ouvragePage_Load;
            MouseEnter += ouvragePage_MouseEnter;
            flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)image_livre_info).EndInit();
            ((System.ComponentModel.ISupportInitialize)A2).EndInit();
            A3.ResumeLayout(false);
            A3.PerformLayout();
            S1.ResumeLayout(false);
            S1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)S3).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            R1.ResumeLayout(false);
            R1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)R2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private Label label1;
        private Button btn_supp_info;
        private Button btn_modifier_info;
        private Panel panel1;
        private Label label12;
        public TextBox code_livre_info;
        private Label label13;
        public PictureBox image_livre_info;
        public ComboBox categorie_livre_info;
        private Label label10;
        public TextBox copie_livre_info;
        private Label label8;
        public TextBox datePub_livre_info;
        private Label label6;
        public TextBox Auteur_livre_info;
        private Label label4;
        private Label label3;
        public TextBox titre_livre_info;
        public ComboBox statut_livre_info;
        private TextBox TextRecherche;
        private ComboBox filtre_cat;
        private Label aucun;
        private PictureBox A2;
        private Panel A3;
        private Label A1;
        private Panel S1;
        private Label S2;
        private PictureBox S3;
        private border border1;
        private Panel panel2;
        private Panel panel3;
        private Panel R1;
        private Label R3;
        private PictureBox R2;
        private Panel panel7;
        private Label alert1;
    }
}
