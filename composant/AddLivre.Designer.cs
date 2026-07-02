namespace GestionBibliotheque.composant
{
    partial class AddLivre
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddLivre));
            underLine = new Panel();
            label1 = new Label();
            btn_annuler_livre = new Button();
            label12 = new Label();
            code_livre = new TextBox();
            image_livre_info = new PictureBox();
            categorie_livre = new ComboBox();
            label10 = new Label();
            copie_livre = new TextBox();
            label8 = new Label();
            label6 = new Label();
            Auteur_livre = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label3 = new Label();
            titre_livre = new TextBox();
            label2 = new Label();
            btn_ajout_Livre = new Button();
            btn_affiche_livre = new Button();
            Emplacement_livre = new ComboBox();
            dateP_livre = new DateTimePicker();
            toolTip1 = new ToolTip(components);
            error = new Label();
            pictureBox3 = new PictureBox();
            panel1 = new Panel();
            button5 = new Button();
            button2 = new Button();
            pictureBox2 = new PictureBox();
            label7 = new Label();
            addLivre_timer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)image_livre_info).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // underLine
            // 
            underLine.BackColor = Color.Gray;
            underLine.Location = new Point(541, 351);
            underLine.Name = "underLine";
            underLine.Size = new Size(125, 1);
            underLine.TabIndex = 72;
            underLine.Visible = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            label1.Location = new Point(47, 307);
            label1.Name = "label1";
            label1.Size = new Size(115, 18);
            label1.TabIndex = 93;
            label1.Text = "Emplacement ";
            // 
            // btn_annuler_livre
            // 
            btn_annuler_livre.BackColor = Color.Transparent;
            btn_annuler_livre.FlatAppearance.BorderColor = Color.FromArgb(191, 115, 48);
            btn_annuler_livre.FlatAppearance.BorderSize = 2;
            btn_annuler_livre.FlatStyle = FlatStyle.Flat;
            btn_annuler_livre.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            btn_annuler_livre.ForeColor = Color.FromArgb(191, 115, 48);
            btn_annuler_livre.Location = new Point(407, 371);
            btn_annuler_livre.Name = "btn_annuler_livre";
            btn_annuler_livre.Size = new Size(162, 39);
            btn_annuler_livre.TabIndex = 90;
            btn_annuler_livre.Text = "Annuler";
            btn_annuler_livre.UseVisualStyleBackColor = false;
            btn_annuler_livre.Click += btn_annuler_livre_Click;
            btn_annuler_livre.MouseEnter += btn_annuler_livre_MouseEnter;
            btn_annuler_livre.MouseLeave += btn_annuler_livre_MouseLeave;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label12.Location = new Point(224, 89);
            label12.Name = "label12";
            label12.Size = new Size(87, 18);
            label12.TabIndex = 88;
            label12.Text = "Code ISBN";
            // 
            // code_livre
            // 
            code_livre.Cursor = Cursors.IBeam;
            code_livre.Font = new Font("Century Gothic", 9F);
            code_livre.ForeColor = Color.Black;
            code_livre.Location = new Point(182, 110);
            code_livre.Name = "code_livre";
            code_livre.PlaceholderText = "Code ISBN...";
            code_livre.Size = new Size(190, 22);
            code_livre.TabIndex = 87;
            // 
            // image_livre_info
            // 
            image_livre_info.BackColor = SystemColors.AppWorkspace;
            image_livre_info.BackgroundImage = Properties.Resources._17463796444371;
            image_livre_info.BackgroundImageLayout = ImageLayout.Center;
            image_livre_info.Cursor = Cursors.Hand;
            image_livre_info.Location = new Point(47, 70);
            image_livre_info.Name = "image_livre_info";
            image_livre_info.Size = new Size(100, 87);
            image_livre_info.SizeMode = PictureBoxSizeMode.Zoom;
            image_livre_info.TabIndex = 85;
            image_livre_info.TabStop = false;
            image_livre_info.Click += image_livre_info_Click;
            // 
            // categorie_livre
            // 
            categorie_livre.BackColor = SystemColors.HighlightText;
            categorie_livre.DrawMode = DrawMode.OwnerDrawFixed;
            categorie_livre.DropDownStyle = ComboBoxStyle.DropDownList;
            categorie_livre.FlatStyle = FlatStyle.System;
            categorie_livre.Font = new Font("Century Gothic", 9F);
            categorie_livre.ForeColor = Color.Gray;
            categorie_livre.FormattingEnabled = true;
            categorie_livre.Location = new Point(169, 261);
            categorie_livre.Name = "categorie_livre";
            categorie_livre.Size = new Size(203, 23);
            categorie_livre.TabIndex = 84;
            categorie_livre.DrawItem += categorie_livre_DrawItem;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            label10.Location = new Point(47, 391);
            label10.Name = "label10";
            label10.Size = new Size(172, 18);
            label10.TabIndex = 83;
            label10.Text = "Nombre d'Exemplaire ";
            // 
            // copie_livre
            // 
            copie_livre.Cursor = Cursors.IBeam;
            copie_livre.Font = new Font("Century Gothic", 9F);
            copie_livre.ForeColor = Color.Black;
            copie_livre.Location = new Point(225, 388);
            copie_livre.Name = "copie_livre";
            copie_livre.PlaceholderText = "Nombre de copie...";
            copie_livre.Size = new Size(147, 22);
            copie_livre.TabIndex = 82;
            copie_livre.TextChanged += copie_livre_TextChanged;
            copie_livre.KeyPress += copie_livre_KeyPress;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            label8.Location = new Point(46, 351);
            label8.Name = "label8";
            label8.Size = new Size(157, 18);
            label8.TabIndex = 81;
            label8.Text = "Date de Publication ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            label6.Location = new Point(47, 217);
            label6.Name = "label6";
            label6.Size = new Size(60, 18);
            label6.TabIndex = 79;
            label6.Text = "Auteur ";
            // 
            // Auteur_livre
            // 
            Auteur_livre.Cursor = Cursors.IBeam;
            Auteur_livre.Font = new Font("Century Gothic", 9F);
            Auteur_livre.ForeColor = Color.Black;
            Auteur_livre.Location = new Point(122, 215);
            Auteur_livre.Name = "Auteur_livre";
            Auteur_livre.PlaceholderText = "Auteur de livre...";
            Auteur_livre.Size = new Size(250, 22);
            Auteur_livre.TabIndex = 78;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            label4.Location = new Point(47, 262);
            label4.Name = "label4";
            label4.Size = new Size(87, 18);
            label4.TabIndex = 77;
            label4.Text = "Categorie ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 11.25F);
            label5.Location = new Point(138, 261);
            label5.Name = "label5";
            label5.Size = new Size(0, 20);
            label5.TabIndex = 76;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            label3.Location = new Point(47, 177);
            label3.Name = "label3";
            label3.Size = new Size(41, 18);
            label3.TabIndex = 75;
            label3.Text = "Titre ";
            // 
            // titre_livre
            // 
            titre_livre.Cursor = Cursors.IBeam;
            titre_livre.Font = new Font("Century Gothic", 9F);
            titre_livre.ForeColor = Color.Black;
            titre_livre.Location = new Point(122, 175);
            titre_livre.Name = "titre_livre";
            titre_livre.PlaceholderText = "Titre de livre...";
            titre_livre.Size = new Size(250, 22);
            titre_livre.TabIndex = 74;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 11.25F);
            label2.Location = new Point(138, 215);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 73;
            // 
            // btn_ajout_Livre
            // 
            btn_ajout_Livre.BackColor = Color.Transparent;
            btn_ajout_Livre.FlatAppearance.BorderColor = Color.FromArgb(191, 115, 48);
            btn_ajout_Livre.FlatAppearance.BorderSize = 2;
            btn_ajout_Livre.FlatStyle = FlatStyle.Flat;
            btn_ajout_Livre.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            btn_ajout_Livre.ForeColor = Color.FromArgb(191, 115, 48);
            btn_ajout_Livre.Location = new Point(628, 371);
            btn_ajout_Livre.Name = "btn_ajout_Livre";
            btn_ajout_Livre.Size = new Size(162, 39);
            btn_ajout_Livre.TabIndex = 94;
            btn_ajout_Livre.Text = "Ajouter livre";
            btn_ajout_Livre.UseVisualStyleBackColor = false;
            btn_ajout_Livre.Click += btn_ajout_Livre_Click;
            btn_ajout_Livre.MouseEnter += btn_ajout_Livre_MouseEnter;
            btn_ajout_Livre.MouseLeave += btn_ajout_Livre_MouseLeave;
            // 
            // btn_affiche_livre
            // 
            btn_affiche_livre.BackColor = Color.Transparent;
            btn_affiche_livre.FlatAppearance.BorderSize = 0;
            btn_affiche_livre.FlatStyle = FlatStyle.Flat;
            btn_affiche_livre.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_affiche_livre.Image = Properties.Resources.star1;
            btn_affiche_livre.ImageAlign = ContentAlignment.MiddleLeft;
            btn_affiche_livre.Location = new Point(337, 441);
            btn_affiche_livre.Name = "btn_affiche_livre";
            btn_affiche_livre.Size = new Size(168, 32);
            btn_affiche_livre.TabIndex = 96;
            btn_affiche_livre.Text = "Voir les livres existants";
            btn_affiche_livre.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn_affiche_livre.UseVisualStyleBackColor = false;
            btn_affiche_livre.Click += btn_affiche_livre_Click;
            // 
            // Emplacement_livre
            // 
            Emplacement_livre.DrawMode = DrawMode.OwnerDrawFixed;
            Emplacement_livre.DropDownStyle = ComboBoxStyle.DropDownList;
            Emplacement_livre.FlatStyle = FlatStyle.System;
            Emplacement_livre.Font = new Font("Century Gothic", 9F);
            Emplacement_livre.ForeColor = Color.Gray;
            Emplacement_livre.FormattingEnabled = true;
            Emplacement_livre.Location = new Point(169, 304);
            Emplacement_livre.Name = "Emplacement_livre";
            Emplacement_livre.Size = new Size(203, 23);
            Emplacement_livre.TabIndex = 97;
            Emplacement_livre.DrawItem += statut_livre_DrawItem;
            // 
            // dateP_livre
            // 
            dateP_livre.Format = DateTimePickerFormat.Short;
            dateP_livre.Location = new Point(224, 348);
            dateP_livre.Name = "dateP_livre";
            dateP_livre.Size = new Size(147, 23);
            dateP_livre.TabIndex = 99;
            // 
            // error
            // 
            error.AutoSize = true;
            error.Font = new Font("Century Gothic", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            error.ForeColor = Color.Red;
            error.Location = new Point(105, 414);
            error.Name = "error";
            error.Size = new Size(42, 16);
            error.TabIndex = 100;
            error.Text = "label7";
            error.Visible = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.lib7;
            pictureBox3.Location = new Point(407, 70);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(383, 258);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 101;
            pictureBox3.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(191, 115, 48);
            panel1.Controls.Add(button5);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(label7);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(830, 33);
            panel1.TabIndex = 102;
            // 
            // button5
            // 
            button5.Cursor = Cursors.Hand;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatAppearance.MouseDownBackColor = Color.Silver;
            button5.FlatAppearance.MouseOverBackColor = Color.Silver;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Image = (Image)resources.GetObject("button5.Image");
            button5.Location = new Point(797, 0);
            button5.Margin = new Padding(4);
            button5.Name = "button5";
            button5.Size = new Size(33, 28);
            button5.TabIndex = 129;
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button2
            // 
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseDownBackColor = Color.Silver;
            button2.FlatAppearance.MouseOverBackColor = Color.Silver;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Image = (Image)resources.GetObject("button2.Image");
            button2.Location = new Point(765, 0);
            button2.Margin = new Padding(4);
            button2.Name = "button2";
            button2.Size = new Size(24, 28);
            button2.TabIndex = 130;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.open_book_icon_1531853;
            pictureBox2.Location = new Point(11, 2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(46, 28);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(315, 6);
            label7.Name = "label7";
            label7.Size = new Size(179, 19);
            label7.TabIndex = 0;
            label7.Text = "Ajouter Nouveau Livre";
            // 
            // addLivre_timer
            // 
            addLivre_timer.Enabled = true;
            addLivre_timer.Interval = 1;
            addLivre_timer.Tick += addLivre_timer_Tick;
            // 
            // AddLivre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(830, 486);
            Controls.Add(panel1);
            Controls.Add(pictureBox3);
            Controls.Add(error);
            Controls.Add(dateP_livre);
            Controls.Add(Emplacement_livre);
            Controls.Add(code_livre);
            Controls.Add(label12);
            Controls.Add(btn_affiche_livre);
            Controls.Add(btn_ajout_Livre);
            Controls.Add(underLine);
            Controls.Add(label1);
            Controls.Add(btn_annuler_livre);
            Controls.Add(image_livre_info);
            Controls.Add(categorie_livre);
            Controls.Add(label10);
            Controls.Add(copie_livre);
            Controls.Add(label8);
            Controls.Add(label6);
            Controls.Add(Auteur_livre);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(titre_livre);
            Controls.Add(label2);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "AddLivre";
            Opacity = 0D;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ajouter Livre";
            Load += AddLivre_Load;
            ((System.ComponentModel.ISupportInitialize)image_livre_info).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel underLine;
        private Label label1;
        public TextBox statut_livre_info;
        private Button add_livre_info;
        private Button btn_supp_info;
        private Label label12;
        public TextBox code_livre_info;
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
        private Button btn_ajout_Livre;
        private Button btn_affiche_livre;
        public ComboBox Emplacement_livre;
        private Button btn_annuler_livre;
        private TextBox code_livre;
        private ComboBox categorie_livre;
        private TextBox copie_livre;
        private TextBox Auteur_livre;
        private TextBox titre_livre;
        private DateTimePicker dateP_livre;
        private ToolTip toolTip1;
        private Label error;
        private PictureBox pictureBox3;
        private Panel panel1;
        private PictureBox pictureBox2;
        private Label label7;
        private Button button5;
        private Button button2;
        private System.Windows.Forms.Timer addLivre_timer;
    }
}