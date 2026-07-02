namespace GestionBibliotheque.Adherent
{
    partial class PretDomicile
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
            border1 = new GestionBibliotheque.composant.border();
            codeMembre = new Label();
            label2 = new Label();
            metier = new TextBox();
            btn_supp_info = new Button();
            btn_modifier_info = new Button();
            label12 = new Label();
            nom_adherent_info = new TextBox();
            label6 = new Label();
            adresse_adherent_info = new TextBox();
            label4 = new Label();
            label3 = new Label();
            email_adherent_info = new TextBox();
            border2 = new GestionBibliotheque.composant.border();
            RechercheMembre = new TextBox();
            filtre_cat = new ComboBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            vide = new Panel();
            aucun = new Label();
            id = new Label();
            label5 = new Label();
            label7 = new Label();
            label8 = new Label();
            panel1 = new Panel();
            LabTitre = new Label();
            LabDate = new Label();
            LabEtat = new Label();
            panel2 = new Panel();
            flowLayoutPanel1.SuspendLayout();
            vide.SuspendLayout();
            SuspendLayout();
            // 
            // border1
            // 
            border1.BackColor = Color.FromArgb(250, 250, 250);
            border1.Location = new Point(467, 11);
            border1.Name = "border1";
            border1.Size = new Size(370, 414);
            border1.TabIndex = 124;
            // 
            // codeMembre
            // 
            codeMembre.AutoSize = true;
            codeMembre.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            codeMembre.ForeColor = Color.FromArgb(161, 97, 40);
            codeMembre.Location = new Point(701, 34);
            codeMembre.Name = "codeMembre";
            codeMembre.Size = new Size(62, 17);
            codeMembre.TabIndex = 140;
            codeMembre.Text = "*********";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(250, 250, 250);
            label2.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(546, 33);
            label2.Name = "label2";
            label2.Size = new Size(137, 18);
            label2.TabIndex = 139;
            label2.Text = "N° Recuperation :";
            // 
            // metier
            // 
            metier.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            metier.ForeColor = Color.FromArgb(161, 97, 40);
            metier.Location = new Point(571, 161);
            metier.Name = "metier";
            metier.Size = new Size(245, 23);
            metier.TabIndex = 138;
            // 
            // btn_supp_info
            // 
            btn_supp_info.BackColor = Color.FromArgb(250, 250, 250);
            btn_supp_info.FlatAppearance.BorderColor = Color.FromArgb(161, 97, 40);
            btn_supp_info.FlatAppearance.BorderSize = 2;
            btn_supp_info.FlatStyle = FlatStyle.Flat;
            btn_supp_info.Font = new Font("Century Gothic", 9F, FontStyle.Bold);
            btn_supp_info.ForeColor = Color.FromArgb(161, 97, 40);
            btn_supp_info.Location = new Point(496, 380);
            btn_supp_info.Name = "btn_supp_info";
            btn_supp_info.Size = new Size(140, 27);
            btn_supp_info.TabIndex = 134;
            btn_supp_info.Text = "Supprimer";
            btn_supp_info.UseVisualStyleBackColor = false;
            btn_supp_info.Click += btn_supp_info_Click;
            btn_supp_info.MouseEnter += btn_supp_info_MouseEnter_1;
            btn_supp_info.MouseLeave += btn_supp_info_MouseLeave_1;
            // 
            // btn_modifier_info
            // 
            btn_modifier_info.BackColor = Color.FromArgb(250, 250, 250);
            btn_modifier_info.FlatAppearance.BorderColor = Color.FromArgb(161, 97, 40);
            btn_modifier_info.FlatAppearance.BorderSize = 2;
            btn_modifier_info.FlatStyle = FlatStyle.Flat;
            btn_modifier_info.Font = new Font("Century Gothic", 9F, FontStyle.Bold);
            btn_modifier_info.ForeColor = Color.FromArgb(161, 97, 40);
            btn_modifier_info.Location = new Point(676, 380);
            btn_modifier_info.Name = "btn_modifier_info";
            btn_modifier_info.Size = new Size(140, 27);
            btn_modifier_info.TabIndex = 133;
            btn_modifier_info.Text = "Modifier";
            btn_modifier_info.UseVisualStyleBackColor = false;
            btn_modifier_info.Click += btn_modifier_info_Click;
            btn_modifier_info.MouseEnter += btn_modifier_info_MouseEnter_1;
            btn_modifier_info.MouseLeave += btn_modifier_info_MouseLeave_1;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.FromArgb(250, 250, 250);
            label12.Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(485, 75);
            label12.Name = "label12";
            label12.Size = new Size(51, 20);
            label12.TabIndex = 131;
            label12.Text = "Nom :";
            // 
            // nom_adherent_info
            // 
            nom_adherent_info.Cursor = Cursors.Hand;
            nom_adherent_info.Font = new Font("Century Gothic", 9.75F);
            nom_adherent_info.ForeColor = Color.FromArgb(161, 97, 40);
            nom_adherent_info.Location = new Point(571, 75);
            nom_adherent_info.Name = "nom_adherent_info";
            nom_adherent_info.Size = new Size(245, 23);
            nom_adherent_info.TabIndex = 130;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.FromArgb(250, 250, 250);
            label6.Font = new Font("Century Gothic", 11.25F);
            label6.Location = new Point(483, 205);
            label6.Name = "label6";
            label6.Size = new Size(75, 20);
            label6.TabIndex = 129;
            label6.Text = "Adresse :";
            // 
            // adresse_adherent_info
            // 
            adresse_adherent_info.Cursor = Cursors.Hand;
            adresse_adherent_info.Font = new Font("Century Gothic", 9.75F);
            adresse_adherent_info.ForeColor = Color.FromArgb(161, 97, 40);
            adresse_adherent_info.Location = new Point(571, 205);
            adresse_adherent_info.Name = "adresse_adherent_info";
            adresse_adherent_info.Size = new Size(245, 23);
            adresse_adherent_info.TabIndex = 128;
            adresse_adherent_info.TextChanged += adresse_adherent_info_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(250, 250, 250);
            label4.Font = new Font("Century Gothic", 11.25F);
            label4.Location = new Point(483, 161);
            label4.Name = "label4";
            label4.Size = new Size(65, 20);
            label4.TabIndex = 127;
            label4.Text = "Métier :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(250, 250, 250);
            label3.Font = new Font("Century Gothic", 11.25F);
            label3.Location = new Point(485, 117);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 126;
            label3.Text = "Email :";
            // 
            // email_adherent_info
            // 
            email_adherent_info.Cursor = Cursors.Hand;
            email_adherent_info.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            email_adherent_info.ForeColor = Color.FromArgb(161, 97, 40);
            email_adherent_info.Location = new Point(571, 117);
            email_adherent_info.Name = "email_adherent_info";
            email_adherent_info.Size = new Size(245, 23);
            email_adherent_info.TabIndex = 125;
            // 
            // border2
            // 
            border2.BackColor = Color.FromArgb(250, 250, 250);
            border2.Location = new Point(26, 11);
            border2.Name = "border2";
            border2.Size = new Size(382, 414);
            border2.TabIndex = 141;
            // 
            // RechercheMembre
            // 
            RechercheMembre.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RechercheMembre.ForeColor = Color.Gray;
            RechercheMembre.Location = new Point(37, 21);
            RechercheMembre.Name = "RechercheMembre";
            RechercheMembre.Size = new Size(230, 22);
            RechercheMembre.TabIndex = 144;
            RechercheMembre.Text = "Tapez pour rechercher...";
            RechercheMembre.Enter += RechercheMembre_Enter;
            // 
            // filtre_cat
            // 
            filtre_cat.BackColor = Color.FromArgb(250, 250, 250);
            filtre_cat.Font = new Font("Century Gothic", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            filtre_cat.FormattingEnabled = true;
            filtre_cat.Location = new Point(273, 21);
            filtre_cat.Name = "filtre_cat";
            filtre_cat.Size = new Size(123, 24);
            filtre_cat.TabIndex = 143;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BackColor = Color.Transparent;
            flowLayoutPanel1.Controls.Add(vide);
            flowLayoutPanel1.Location = new Point(37, 51);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(359, 356);
            flowLayoutPanel1.TabIndex = 142;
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
            // id
            // 
            id.AutoSize = true;
            id.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            id.ForeColor = SystemColors.Control;
            id.Location = new Point(423, 448);
            id.Name = "id";
            id.Size = new Size(38, 13);
            id.TabIndex = 145;
            id.Text = "label5";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.FromArgb(250, 250, 250);
            label5.Font = new Font("Century Gothic", 9F);
            label5.Location = new Point(523, 339);
            label5.Name = "label5";
            label5.Size = new Size(101, 17);
            label5.TabIndex = 150;
            label5.Text = "Etat d'emprunt :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.FromArgb(250, 250, 250);
            label7.Font = new Font("Century Gothic", 9F);
            label7.Location = new Point(522, 309);
            label7.Name = "label7";
            label7.Size = new Size(129, 17);
            label7.TabIndex = 148;
            label7.Text = "Date de Restitution :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.FromArgb(250, 250, 250);
            label8.Font = new Font("Century Gothic", 9F);
            label8.Location = new Point(523, 277);
            label8.Name = "label8";
            label8.Size = new Size(71, 17);
            label8.TabIndex = 147;
            label8.Text = "Titre Livre :";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Silver;
            panel1.Location = new Point(563, 251);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 1);
            panel1.TabIndex = 152;
            // 
            // LabTitre
            // 
            LabTitre.AutoSize = true;
            LabTitre.Font = new Font("Century Gothic", 9F, FontStyle.Italic);
            LabTitre.Location = new Point(618, 277);
            LabTitre.Name = "LabTitre";
            LabTitre.Size = new Size(61, 16);
            LabTitre.TabIndex = 153;
            LabTitre.Text = "*********";
            // 
            // LabDate
            // 
            LabDate.AutoSize = true;
            LabDate.Font = new Font("Century Gothic", 9F, FontStyle.Italic);
            LabDate.Location = new Point(667, 309);
            LabDate.Name = "LabDate";
            LabDate.Size = new Size(61, 16);
            LabDate.TabIndex = 154;
            LabDate.Text = "*********";
            // 
            // LabEtat
            // 
            LabEtat.AutoSize = true;
            LabEtat.Font = new Font("Century Gothic", 9F, FontStyle.Italic);
            LabEtat.Location = new Point(653, 339);
            LabEtat.Name = "LabEtat";
            LabEtat.Size = new Size(61, 16);
            LabEtat.TabIndex = 155;
            LabEtat.Text = "*********";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Silver;
            panel2.Location = new Point(515, 277);
            panel2.Name = "panel2";
            panel2.Size = new Size(1, 78);
            panel2.TabIndex = 153;
            // 
            // PretDomicile
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(LabEtat);
            Controls.Add(LabDate);
            Controls.Add(LabTitre);
            Controls.Add(panel1);
            Controls.Add(label5);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(id);
            Controls.Add(RechercheMembre);
            Controls.Add(filtre_cat);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(codeMembre);
            Controls.Add(border2);
            Controls.Add(label2);
            Controls.Add(metier);
            Controls.Add(btn_supp_info);
            Controls.Add(btn_modifier_info);
            Controls.Add(label12);
            Controls.Add(nom_adherent_info);
            Controls.Add(label6);
            Controls.Add(adresse_adherent_info);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(email_adherent_info);
            Controls.Add(border1);
            Name = "PretDomicile";
            Size = new Size(862, 466);
            flowLayoutPanel1.ResumeLayout(false);
            vide.ResumeLayout(false);
            vide.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private composant.border border1;
        private Label codeMembre;
        private Label label2;
        private TextBox metier;
        private Button btn_supp_info;
        private Button btn_modifier_info;
        private Label label12;
        public TextBox nom_adherent_info;
        private Label label6;
        public TextBox adresse_adherent_info;
        private Label label4;
        private Label label3;
        public TextBox email_adherent_info;
        private composant.border border2;
        private TextBox RechercheMembre;
        private ComboBox filtre_cat;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label aucun;
        private Label id;
        private Panel vide;
        private Label label5;
        private Label label7;
        private Label label8;
        private Panel panel1;
        private Label LabTitre;
        private Label LabDate;
        private Label LabEtat;
        private Panel panel2;
    }
}
