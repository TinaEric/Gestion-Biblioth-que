namespace GestionBibliotheque.Adherents
{
    partial class adherentPage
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
            underLine = new Panel();
            btn_supp_info = new Button();
            btn_modifier_info = new Button();
            panel1 = new Panel();
            label12 = new Label();
            nom_adherent_info = new TextBox();
            label6 = new Label();
            adresse_adherent_info = new TextBox();
            label4 = new Label();
            label3 = new Label();
            email_adherent_info = new TextBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            aucun = new Label();
            filtre_cat = new ComboBox();
            RechercheMembre = new TextBox();
            metier = new TextBox();
            label2 = new Label();
            id = new TextBox();
            codeMembre = new Label();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // underLine
            // 
            underLine.BackColor = Color.FromArgb(161, 97, 40);
            underLine.Location = new Point(600, 431);
            underLine.Name = "underLine";
            underLine.Size = new Size(125, 1);
            underLine.TabIndex = 93;
            underLine.Visible = false;
            // 
            // btn_supp_info
            // 
            btn_supp_info.BackColor = Color.Transparent;
            btn_supp_info.FlatAppearance.BorderColor = Color.FromArgb(161, 97, 40);
            btn_supp_info.FlatAppearance.BorderSize = 2;
            btn_supp_info.FlatStyle = FlatStyle.Flat;
            btn_supp_info.Font = new Font("Century Gothic", 9F, FontStyle.Bold);
            btn_supp_info.ForeColor = Color.FromArgb(161, 97, 40);
            btn_supp_info.Location = new Point(493, 374);
            btn_supp_info.Name = "btn_supp_info";
            btn_supp_info.Size = new Size(140, 27);
            btn_supp_info.TabIndex = 91;
            btn_supp_info.Text = "Supprimer";
            btn_supp_info.UseVisualStyleBackColor = false;
            btn_supp_info.Click += btn_supp_info_Click;
            btn_supp_info.MouseEnter += btn_supp_info_MouseEnter_1;
            btn_supp_info.MouseLeave += btn_supp_info_MouseLeave_1;
            // 
            // btn_modifier_info
            // 
            btn_modifier_info.BackColor = Color.Transparent;
            btn_modifier_info.FlatAppearance.BorderColor = Color.FromArgb(161, 97, 40);
            btn_modifier_info.FlatAppearance.BorderSize = 2;
            btn_modifier_info.FlatStyle = FlatStyle.Flat;
            btn_modifier_info.Font = new Font("Century Gothic", 9F, FontStyle.Bold);
            btn_modifier_info.ForeColor = Color.FromArgb(161, 97, 40);
            btn_modifier_info.Location = new Point(686, 374);
            btn_modifier_info.Name = "btn_modifier_info";
            btn_modifier_info.Size = new Size(140, 27);
            btn_modifier_info.TabIndex = 90;
            btn_modifier_info.Text = "Modifier";
            btn_modifier_info.UseVisualStyleBackColor = false;
            btn_modifier_info.Click += btn_modifier_info_Click;
            btn_modifier_info.MouseEnter += btn_modifier_info_MouseEnter_1;
            btn_modifier_info.MouseLeave += btn_modifier_info_MouseLeave_1;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDarkDark;
            panel1.Location = new Point(469, 50);
            panel1.Name = "panel1";
            panel1.Size = new Size(1, 375);
            panel1.TabIndex = 89;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(493, 100);
            label12.Name = "label12";
            label12.Size = new Size(51, 20);
            label12.TabIndex = 88;
            label12.Text = "Nom :";
            // 
            // nom_adherent_info
            // 
            nom_adherent_info.Cursor = Cursors.Hand;
            nom_adherent_info.Font = new Font("Century Gothic", 9.75F);
            nom_adherent_info.ForeColor = Color.FromArgb(161, 97, 40);
            nom_adherent_info.Location = new Point(623, 95);
            nom_adherent_info.Name = "nom_adherent_info";
            nom_adherent_info.Size = new Size(203, 23);
            nom_adherent_info.TabIndex = 87;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 11.25F);
            label6.Location = new Point(493, 258);
            label6.Name = "label6";
            label6.Size = new Size(75, 20);
            label6.TabIndex = 79;
            label6.Text = "Adresse :";
            // 
            // adresse_adherent_info
            // 
            adresse_adherent_info.Cursor = Cursors.Hand;
            adresse_adherent_info.Font = new Font("Century Gothic", 9.75F);
            adresse_adherent_info.ForeColor = Color.FromArgb(161, 97, 40);
            adresse_adherent_info.Location = new Point(623, 251);
            adresse_adherent_info.Name = "adresse_adherent_info";
            adresse_adherent_info.Size = new Size(203, 23);
            adresse_adherent_info.TabIndex = 78;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 11.25F);
            label4.Location = new Point(493, 200);
            label4.Name = "label4";
            label4.Size = new Size(65, 20);
            label4.TabIndex = 77;
            label4.Text = "Métier :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 11.25F);
            label3.Location = new Point(495, 147);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 75;
            label3.Text = "Email :";
            // 
            // email_adherent_info
            // 
            email_adherent_info.Cursor = Cursors.Hand;
            email_adherent_info.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            email_adherent_info.ForeColor = Color.FromArgb(161, 97, 40);
            email_adherent_info.Location = new Point(623, 144);
            email_adherent_info.Name = "email_adherent_info";
            email_adherent_info.Size = new Size(203, 23);
            email_adherent_info.TabIndex = 74;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BackColor = SystemColors.Control;
            flowLayoutPanel1.Controls.Add(aucun);
            flowLayoutPanel1.Location = new Point(39, 69);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(380, 369);
            flowLayoutPanel1.TabIndex = 72;
            // 
            // aucun
            // 
            aucun.AutoSize = true;
            aucun.Font = new Font("Century Gothic", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            aucun.Location = new Point(3, 0);
            aucun.Name = "aucun";
            aucun.Size = new Size(148, 16);
            aucun.TabIndex = 1;
            aucun.Text = "Aucune résultat trouvé !";
            aucun.Visible = false;
            // 
            // filtre_cat
            // 
            filtre_cat.BackColor = SystemColors.Control;
            filtre_cat.Font = new Font("Century Gothic", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            filtre_cat.FormattingEnabled = true;
            filtre_cat.Location = new Point(285, 38);
            filtre_cat.Name = "filtre_cat";
            filtre_cat.Size = new Size(125, 24);
            filtre_cat.TabIndex = 97;
            // 
            // RechercheMembre
            // 
            RechercheMembre.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RechercheMembre.ForeColor = Color.Gray;
            RechercheMembre.Location = new Point(30, 37);
            RechercheMembre.Name = "RechercheMembre";
            RechercheMembre.Size = new Size(249, 22);
            RechercheMembre.TabIndex = 98;
            RechercheMembre.Text = "Tapez pour rechercher...";
            RechercheMembre.TextChanged += TextRecherche_TextChanged;
            RechercheMembre.Enter += RechercheMembre_Enter;
            // 
            // metier
            // 
            metier.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            metier.ForeColor = Color.FromArgb(161, 97, 40);
            metier.Location = new Point(631, 197);
            metier.Name = "metier";
            metier.Size = new Size(195, 23);
            metier.TabIndex = 99;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(522, 49);
            label2.Name = "label2";
            label2.Size = new Size(137, 18);
            label2.TabIndex = 101;
            label2.Text = "N° Recuperation :";
            // 
            // id
            // 
            id.BackColor = SystemColors.Control;
            id.BorderStyle = BorderStyle.None;
            id.ForeColor = SystemColors.Control;
            id.Location = new Point(444, 440);
            id.Name = "id";
            id.Size = new Size(100, 16);
            id.TabIndex = 103;
            id.Visible = false;
            // 
            // codeMembre
            // 
            codeMembre.AutoSize = true;
            codeMembre.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            codeMembre.ForeColor = Color.FromArgb(161, 97, 40);
            codeMembre.Location = new Point(677, 50);
            codeMembre.Name = "codeMembre";
            codeMembre.Size = new Size(62, 17);
            codeMembre.TabIndex = 104;
            codeMembre.Text = "*********";
            // 
            // adherentPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(codeMembre);
            Controls.Add(id);
            Controls.Add(label2);
            Controls.Add(metier);
            Controls.Add(RechercheMembre);
            Controls.Add(filtre_cat);
            Controls.Add(underLine);
            Controls.Add(btn_supp_info);
            Controls.Add(btn_modifier_info);
            Controls.Add(panel1);
            Controls.Add(label12);
            Controls.Add(nom_adherent_info);
            Controls.Add(label6);
            Controls.Add(adresse_adherent_info);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(email_adherent_info);
            Controls.Add(flowLayoutPanel1);
            Name = "adherentPage";
            Size = new Size(862, 466);
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel underLine;
        private Button btn_supp_info;
        private Button btn_modifier_info;
        private Panel panel1;
        private Label label12;
        public TextBox nom_adherent_info;
        private Label label6;
        public TextBox adresse_adherent_info;
        private Label label4;
        private Label label3;
        public TextBox email_adherent_info;
        private FlowLayoutPanel flowLayoutPanel1;
        private ComboBox filtre_cat;
        private TextBox RechercheMembre;
        private Label aucun;
        private TextBox metier;
        private Label label2;
        public TextBox idAdherent;
        private TextBox id;
        private Label codeMembre;
        //private Label codeMembre;
    }
}
