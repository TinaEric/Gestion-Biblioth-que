namespace GestionBibliotheque
{
    partial class listeLivre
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
            label12 = new Label();
            code_isn = new TextBox();
            label13 = new Label();
            image_livre = new PictureBox();
            categorie_livre = new ComboBox();
            label10 = new Label();
            capie_livre = new TextBox();
            label11 = new Label();
            label8 = new Label();
            datePub_livre = new TextBox();
            label9 = new Label();
            label6 = new Label();
            Auteur_livre = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label3 = new Label();
            titre_livre = new TextBox();
            label2 = new Label();
            btn_commencer_adherent = new Button();
            listView1 = new ListView();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)image_livre).BeginInit();
            SuspendLayout();
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(529, 68);
            label12.Name = "label12";
            label12.Size = new Size(85, 18);
            label12.TabIndex = 40;
            label12.Text = "Code ISN :";
            // 
            // code_isn
            // 
            code_isn.Font = new Font("Century Gothic", 11.25F);
            code_isn.Location = new Point(473, 99);
            code_isn.Name = "code_isn";
            code_isn.Size = new Size(192, 26);
            code_isn.TabIndex = 39;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Century Gothic", 11.25F);
            label13.Location = new Point(551, 121);
            label13.Name = "label13";
            label13.Size = new Size(0, 20);
            label13.TabIndex = 38;
            // 
            // image_livre
            // 
            image_livre.BackColor = SystemColors.AppWorkspace;
            image_livre.BackgroundImage = Properties.Resources.login_arrow_symbol_entering_back_into_a_square_icon_icons_com_73221_picsay;
            image_livre.BackgroundImageLayout = ImageLayout.Center;
            image_livre.Location = new Point(697, 44);
            image_livre.Name = "image_livre";
            image_livre.Size = new Size(100, 100);
            image_livre.TabIndex = 37;
            image_livre.TabStop = false;
            // 
            // categorie_livre
            // 
            categorie_livre.DropDownStyle = ComboBoxStyle.DropDownList;
            categorie_livre.FlatStyle = FlatStyle.Flat;
            categorie_livre.Font = new Font("Century Gothic", 11.25F);
            categorie_livre.FormattingEnabled = true;
            categorie_livre.Location = new Point(582, 197);
            categorie_livre.Name = "categorie_livre";
            categorie_livre.Size = new Size(215, 28);
            categorie_livre.TabIndex = 36;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Century Gothic", 11.25F);
            label10.Location = new Point(473, 333);
            label10.Name = "label10";
            label10.Size = new Size(172, 20);
            label10.TabIndex = 35;
            label10.Text = "Nombre d'Exemplaire :";
            // 
            // capie_livre
            // 
            capie_livre.Font = new Font("Century Gothic", 11.25F);
            capie_livre.Location = new Point(663, 337);
            capie_livre.Name = "capie_livre";
            capie_livre.Size = new Size(134, 26);
            capie_livre.TabIndex = 34;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Century Gothic", 11.25F);
            label11.Location = new Point(551, 334);
            label11.Name = "label11";
            label11.Size = new Size(0, 20);
            label11.TabIndex = 33;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Century Gothic", 11.25F);
            label8.Location = new Point(473, 291);
            label8.Name = "label8";
            label8.Size = new Size(162, 20);
            label8.TabIndex = 32;
            label8.Text = "Date de Publication :";
            // 
            // datePub_livre
            // 
            datePub_livre.Font = new Font("Century Gothic", 11.25F);
            datePub_livre.Location = new Point(663, 294);
            datePub_livre.Name = "datePub_livre";
            datePub_livre.Size = new Size(134, 26);
            datePub_livre.TabIndex = 31;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Century Gothic", 11.25F);
            label9.Location = new Point(551, 292);
            label9.Name = "label9";
            label9.Size = new Size(0, 20);
            label9.TabIndex = 30;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 11.25F);
            label6.Location = new Point(473, 248);
            label6.Name = "label6";
            label6.Size = new Size(66, 20);
            label6.TabIndex = 29;
            label6.Text = "Auteur :";
            // 
            // Auteur_livre
            // 
            Auteur_livre.Font = new Font("Century Gothic", 11.25F);
            Auteur_livre.Location = new Point(582, 248);
            Auteur_livre.Name = "Auteur_livre";
            Auteur_livre.Size = new Size(215, 26);
            Auteur_livre.TabIndex = 28;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 11.25F);
            label4.Location = new Point(473, 200);
            label4.Name = "label4";
            label4.Size = new Size(92, 20);
            label4.TabIndex = 27;
            label4.Text = "Categorie :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 11.25F);
            label5.Location = new Point(551, 195);
            label5.Name = "label5";
            label5.Size = new Size(0, 20);
            label5.TabIndex = 26;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 11.25F);
            label3.Location = new Point(473, 159);
            label3.Name = "label3";
            label3.Size = new Size(45, 20);
            label3.TabIndex = 25;
            label3.Text = "Titre :";
            // 
            // titre_livre
            // 
            titre_livre.Font = new Font("Century Gothic", 11.25F);
            titre_livre.Location = new Point(582, 159);
            titre_livre.Name = "titre_livre";
            titre_livre.Size = new Size(215, 26);
            titre_livre.TabIndex = 24;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 11.25F);
            label2.Location = new Point(551, 161);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 23;
            // 
            // btn_commencer_adherent
            // 
            btn_commencer_adherent.BackColor = Color.FromArgb(191, 115, 48);
            btn_commencer_adherent.FlatAppearance.BorderSize = 0;
            btn_commencer_adherent.FlatAppearance.MouseDownBackColor = Color.FromArgb(161, 97, 40);
            btn_commencer_adherent.FlatAppearance.MouseOverBackColor = Color.FromArgb(161, 97, 40);
            btn_commencer_adherent.FlatStyle = FlatStyle.Flat;
            btn_commencer_adherent.Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_commencer_adherent.ForeColor = Color.White;
            btn_commencer_adherent.Location = new Point(551, 392);
            btn_commencer_adherent.Name = "btn_commencer_adherent";
            btn_commencer_adherent.Size = new Size(191, 38);
            btn_commencer_adherent.TabIndex = 55;
            btn_commencer_adherent.Text = "Ajouter autre livre";
            btn_commencer_adherent.UseVisualStyleBackColor = false;
            btn_commencer_adherent.Click += btn_commencer_adherent_Click;
            // 
            // listView1
            // 
            listView1.BackColor = Color.Silver;
            listView1.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listView1.ForeColor = SystemColors.MenuText;
            listView1.Location = new Point(96, 77);
            listView1.Name = "listView1";
            listView1.Size = new Size(270, 325);
            listView1.TabIndex = 56;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(259, 29);
            label1.Name = "label1";
            label1.Size = new Size(259, 23);
            label1.TabIndex = 57;
            label1.Text = "Liste des Ouvrage existants";
            // 
            // listeLivre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label1);
            Controls.Add(listView1);
            Controls.Add(btn_commencer_adherent);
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
            Name = "listeLivre";
            Size = new Size(862, 467);
            Load += listeLivre_Load;
            ((System.ComponentModel.ISupportInitialize)image_livre).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label12;
        private TextBox code_isn;
        private Label label13;
        private PictureBox image_livre;
        private ComboBox categorie_livre;
        private Label label10;
        private TextBox capie_livre;
        private Label label11;
        private Label label8;
        private TextBox datePub_livre;
        private Label label9;
        private Label label6;
        private TextBox Auteur_livre;
        private Label label4;
        private Label label5;
        private Label label3;
        private TextBox titre_livre;
        private Label label2;
        private Button btn_commencer_adherent;
        private ListView listView1;
        private Label label1;
    }
}
