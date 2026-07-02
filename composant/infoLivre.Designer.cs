namespace GestionBibliotheque.composant
{
    partial class infoLivre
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
            label5 = new Label();
            label3 = new Label();
            titre_livre_info = new TextBox();
            label2 = new Label();
            btn_modifier_info = new Button();
            add_livre_info = new Button();
            underLine = new Panel();
            btn_supp_info = new Button();
            label1 = new Label();
            statut_livre_info = new TextBox();
            //npgsqlDataAdapter1 = new Npgsql.NpgsqlDataAdapter();
            ((System.ComponentModel.ISupportInitialize)image_livre_info).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDarkDark;
            panel1.Location = new Point(10, 17);
            panel1.Name = "panel1";
            panel1.Size = new Size(1, 375);
            panel1.TabIndex = 42;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label12.Location = new Point(106, 41);
            label12.Name = "label12";
            label12.Size = new Size(86, 18);
            label12.TabIndex = 41;
            label12.Text = "Code ISN :";
            // 
            // code_livre_info
            // 
            code_livre_info.Cursor = Cursors.Hand;
            code_livre_info.Font = new Font("Century Gothic", 9.75F);
            code_livre_info.ForeColor = Color.FromArgb(161, 97, 40);
            code_livre_info.Location = new Point(53, 66);
            code_livre_info.Name = "code_livre_info";
            code_livre_info.Size = new Size(176, 23);
            code_livre_info.TabIndex = 40;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Century Gothic", 11.25F);
            label13.Location = new Point(131, 101);
            label13.Name = "label13";
            label13.Size = new Size(0, 20);
            label13.TabIndex = 39;
            // 
            // image_livre_info
            // 
            image_livre_info.BackColor = SystemColors.AppWorkspace;
            image_livre_info.BackgroundImage = Properties.Resources.login_arrow_symbol_entering_back_into_a_square_icon_icons_com_73221_picsay;
            image_livre_info.BackgroundImageLayout = ImageLayout.Center;
            image_livre_info.Cursor = Cursors.Hand;
            image_livre_info.Location = new Point(277, 11);
            image_livre_info.Name = "image_livre_info";
            image_livre_info.Size = new Size(88, 81);
            image_livre_info.TabIndex = 38;
            image_livre_info.TabStop = false;
            image_livre_info.Click += image_livre_info_Click;
            // 
            // categorie_livre_info
            // 
            categorie_livre_info.FlatStyle = FlatStyle.Flat;
            categorie_livre_info.Font = new Font("Century Gothic", 8.25F);
            categorie_livre_info.FormattingEnabled = true;
            categorie_livre_info.Location = new Point(162, 145);
            categorie_livre_info.Name = "categorie_livre_info";
            categorie_livre_info.Size = new Size(203, 24);
            categorie_livre_info.TabIndex = 37;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Century Gothic", 9.75F, FontStyle.Italic);
            label10.Location = new Point(53, 288);
            label10.Name = "label10";
            label10.Size = new Size(154, 16);
            label10.TabIndex = 36;
            label10.Text = "Nombre d'Exemplaire :";
            // 
            // copie_livre_info
            // 
            copie_livre_info.Cursor = Cursors.Hand;
            copie_livre_info.Font = new Font("Century Gothic", 9.75F);
            copie_livre_info.ForeColor = Color.FromArgb(161, 97, 40);
            copie_livre_info.Location = new Point(231, 282);
            copie_livre_info.Name = "copie_livre_info";
            copie_livre_info.Size = new Size(134, 23);
            copie_livre_info.TabIndex = 35;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Century Gothic", 9.75F, FontStyle.Italic);
            label8.Location = new Point(53, 252);
            label8.Name = "label8";
            label8.Size = new Size(145, 16);
            label8.TabIndex = 33;
            label8.Text = "Date de Publication :";
            // 
            // datePub_livre_info
            // 
            datePub_livre_info.Cursor = Cursors.Hand;
            datePub_livre_info.Font = new Font("Century Gothic", 9.75F);
            datePub_livre_info.ForeColor = Color.FromArgb(161, 97, 40);
            datePub_livre_info.Location = new Point(231, 249);
            datePub_livre_info.Name = "datePub_livre_info";
            datePub_livre_info.Size = new Size(134, 23);
            datePub_livre_info.TabIndex = 32;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 9.75F, FontStyle.Italic);
            label6.Location = new Point(53, 183);
            label6.Name = "label6";
            label6.Size = new Size(58, 16);
            label6.TabIndex = 30;
            label6.Text = "Auteur :";
            // 
            // Auteur_livre_info
            // 
            Auteur_livre_info.Cursor = Cursors.Hand;
            Auteur_livre_info.Font = new Font("Century Gothic", 9.75F);
            Auteur_livre_info.ForeColor = Color.FromArgb(161, 97, 40);
            Auteur_livre_info.Location = new Point(162, 181);
            Auteur_livre_info.Name = "Auteur_livre_info";
            Auteur_livre_info.Size = new Size(203, 23);
            Auteur_livre_info.TabIndex = 29;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(53, 149);
            label4.Name = "label4";
            label4.Size = new Size(75, 16);
            label4.TabIndex = 28;
            label4.Text = "Categorie :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 11.25F);
            label5.Location = new Point(131, 175);
            label5.Name = "label5";
            label5.Size = new Size(0, 20);
            label5.TabIndex = 27;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 9.75F, FontStyle.Italic);
            label3.Location = new Point(53, 110);
            label3.Name = "label3";
            label3.Size = new Size(40, 16);
            label3.TabIndex = 26;
            label3.Text = "Titre :";
            // 
            // titre_livre_info
            // 
            titre_livre_info.Cursor = Cursors.Hand;
            titre_livre_info.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            titre_livre_info.ForeColor = Color.FromArgb(161, 97, 40);
            titre_livre_info.Location = new Point(162, 109);
            titre_livre_info.Name = "titre_livre_info";
            titre_livre_info.Size = new Size(203, 23);
            titre_livre_info.TabIndex = 25;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 11.25F);
            label2.Location = new Point(131, 141);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 24;
            // 
            // btn_modifier_info
            // 
            btn_modifier_info.BackColor = Color.Transparent;
            btn_modifier_info.FlatAppearance.BorderColor = Color.FromArgb(161, 97, 40);
            btn_modifier_info.FlatAppearance.BorderSize = 2;
            btn_modifier_info.FlatStyle = FlatStyle.Flat;
            btn_modifier_info.Font = new Font("Century Gothic", 9F, FontStyle.Bold);
            btn_modifier_info.ForeColor = Color.FromArgb(161, 97, 40);
            btn_modifier_info.Location = new Point(225, 327);
            btn_modifier_info.Name = "btn_modifier_info";
            btn_modifier_info.Size = new Size(140, 27);
            btn_modifier_info.TabIndex = 43;
            btn_modifier_info.Text = "Modifier";
            btn_modifier_info.UseVisualStyleBackColor = false;
            btn_modifier_info.Click += btn_modifier_info_Click;
            btn_modifier_info.MouseEnter += btn_modifier_info_MouseEnter;
            btn_modifier_info.MouseLeave += btn_modifier_info_MouseLeave;
            // 
            // add_livre_info
            // 
            add_livre_info.FlatAppearance.BorderSize = 0;
            add_livre_info.FlatStyle = FlatStyle.Flat;
            add_livre_info.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            add_livre_info.ForeColor = Color.FromArgb(161, 97, 40);
            add_livre_info.Image = Properties.Resources.AjouterOrange;
            add_livre_info.ImageAlign = ContentAlignment.MiddleLeft;
            add_livre_info.Location = new Point(106, 369);
            add_livre_info.Name = "add_livre_info";
            add_livre_info.Size = new Size(172, 28);
            add_livre_info.TabIndex = 45;
            add_livre_info.Text = "Ajouter nouveau Livre";
            add_livre_info.TextAlign = ContentAlignment.MiddleRight;
            add_livre_info.UseVisualStyleBackColor = true;
            add_livre_info.Click += add_livre_info_Click;
            add_livre_info.MouseEnter += add_livre_info_MouseEnter;
            add_livre_info.MouseLeave += add_livre_info_MouseLeave;
            // 
            // underLine
            // 
            underLine.BackColor = Color.FromArgb(161, 97, 40);
            underLine.Location = new Point(145, 390);
            underLine.Name = "underLine";
            underLine.Size = new Size(125, 1);
            underLine.TabIndex = 46;
            underLine.Visible = false;
            underLine.MouseEnter += add_livre_info_MouseEnter;
            underLine.MouseLeave += add_livre_info_MouseLeave;
            // 
            // btn_supp_info
            // 
            btn_supp_info.BackColor = Color.Transparent;
            btn_supp_info.FlatAppearance.BorderColor = Color.FromArgb(161, 97, 40);
            btn_supp_info.FlatAppearance.BorderSize = 2;
            btn_supp_info.FlatStyle = FlatStyle.Flat;
            btn_supp_info.Font = new Font("Century Gothic", 9F, FontStyle.Bold);
            btn_supp_info.ForeColor = Color.FromArgb(161, 97, 40);
            btn_supp_info.Location = new Point(32, 327);
            btn_supp_info.Name = "btn_supp_info";
            btn_supp_info.Size = new Size(140, 27);
            btn_supp_info.TabIndex = 44;
            btn_supp_info.Text = "Supprimer";
            btn_supp_info.UseVisualStyleBackColor = false;
            btn_supp_info.Click += btn_supp_info_Click;
            btn_supp_info.MouseEnter += btn_supp_info_MouseEnter;
            btn_supp_info.MouseLeave += btn_supp_info_MouseLeave;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 9.75F, FontStyle.Italic);
            label1.Location = new Point(53, 217);
            label1.Name = "label1";
            label1.Size = new Size(53, 16);
            label1.TabIndex = 48;
            label1.Text = "Statut :";
            // 
            // statut_livre_info
            // 
            statut_livre_info.Cursor = Cursors.Hand;
            statut_livre_info.Font = new Font("Century Gothic", 9.75F);
            statut_livre_info.ForeColor = Color.FromArgb(161, 97, 40);
            statut_livre_info.Location = new Point(162, 214);
            statut_livre_info.Name = "statut_livre_info";
            statut_livre_info.Size = new Size(203, 23);
            statut_livre_info.TabIndex = 47;
            // 
            // npgsqlDataAdapter1
            //// 
            //npgsqlDataAdapter1.DeleteCommand = null;
            //npgsqlDataAdapter1.InsertCommand = null;
            //npgsqlDataAdapter1.SelectCommand = null;
            //npgsqlDataAdapter1.UpdateCommand = null;
            //// 
            // infoLivre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(label1);
            Controls.Add(statut_livre_info);
            Controls.Add(underLine);
            Controls.Add(add_livre_info);
            Controls.Add(btn_supp_info);
            Controls.Add(btn_modifier_info);
            Controls.Add(panel1);
            Controls.Add(label12);
            Controls.Add(code_livre_info);
            Controls.Add(label13);
            Controls.Add(image_livre_info);
            Controls.Add(categorie_livre_info);
            Controls.Add(label10);
            Controls.Add(copie_livre_info);
            Controls.Add(label8);
            Controls.Add(datePub_livre_info);
            Controls.Add(label6);
            Controls.Add(Auteur_livre_info);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(titre_livre_info);
            Controls.Add(label2);
            Name = "infoLivre";
            Size = new Size(752, 542);
            ((System.ComponentModel.ISupportInitialize)image_livre_info).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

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
        private Label label5;
        private Label label3;
        public TextBox titre_livre_info;
        private Label label2;
        private Button btn_modifier_info;
        private Button add_livre_info;
        private Panel underLine;
        private Button btn_supp_info;
        private Label label1;
        public TextBox statut_livre_info;
        //private Npgsql.NpgsqlDataAdapter npgsqlDataAdapter1;
    }
}
