namespace GestionBibliotheque.composant
{
    partial class fenetreAjouteLivre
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fenetreAjouteLivre));
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            btn_affiche_livre = new Button();
            pictureBox3 = new PictureBox();
            btn_ajout_livre = new Button();
            Btn_annuler_livre = new Button();
            panel1 = new Panel();
            label12 = new Label();
            code_isn = new TextBox();
            label13 = new Label();
            image_livre = new PictureBox();
            categorie_livre = new ComboBox();
            label10 = new Label();
            capie_livre = new TextBox();
            label11 = new Label();
            label8 = new Label();
            label9 = new Label();
            label6 = new Label();
            label4 = new Label();
            label5 = new Label();
            label3 = new Label();
            titre_livre = new TextBox();
            label2 = new Label();
            label1 = new Label();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            minimise_btn = new Button();
            quite = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            fond_boxtext = new Panel();
            fond2 = new Panel();
            auteur_livre = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)image_livre).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            fond_boxtext.SuspendLayout();
            fond2.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._463575;
            pictureBox1.Location = new Point(804, 391);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(119, 154);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BorderStyle = BorderStyle.Fixed3D;
            pictureBox2.Image = Properties.Resources.cercle__1_1;
            pictureBox2.Location = new Point(-168, -68);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(641, 580);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // btn_affiche_livre
            // 
            btn_affiche_livre.FlatAppearance.BorderSize = 0;
            btn_affiche_livre.FlatStyle = FlatStyle.Flat;
            btn_affiche_livre.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_affiche_livre.Image = Properties.Resources.star1;
            btn_affiche_livre.ImageAlign = ContentAlignment.MiddleLeft;
            btn_affiche_livre.Location = new Point(356, 425);
            btn_affiche_livre.Name = "btn_affiche_livre";
            btn_affiche_livre.Size = new Size(168, 32);
            btn_affiche_livre.TabIndex = 57;
            btn_affiche_livre.Text = "Voir les livres existants";
            btn_affiche_livre.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn_affiche_livre.UseVisualStyleBackColor = true;
            btn_affiche_livre.Click += quite_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.FromArgb(191, 115, 48);
            pictureBox3.BackgroundImage = Properties.Resources.a_cpng;
            pictureBox3.Location = new Point(7, 15);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(84, 63);
            pictureBox3.TabIndex = 56;
            pictureBox3.TabStop = false;
            // 
            // btn_ajout_livre
            // 
            btn_ajout_livre.BackColor = Color.Transparent;
            btn_ajout_livre.FlatAppearance.BorderColor = Color.FromArgb(191, 115, 48);
            btn_ajout_livre.FlatAppearance.BorderSize = 2;
            btn_ajout_livre.FlatStyle = FlatStyle.Flat;
            btn_ajout_livre.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            btn_ajout_livre.ForeColor = Color.FromArgb(191, 115, 48);
            btn_ajout_livre.Location = new Point(663, 367);
            btn_ajout_livre.Name = "btn_ajout_livre";
            btn_ajout_livre.Size = new Size(191, 38);
            btn_ajout_livre.TabIndex = 54;
            btn_ajout_livre.Text = "Ajouter livre";
            btn_ajout_livre.UseVisualStyleBackColor = false;
            btn_ajout_livre.Click += btn_ajout_livre_Click;
            btn_ajout_livre.MouseEnter += btn_ajout_livre_MouseEnter;
            btn_ajout_livre.MouseLeave += btn_ajout_livre_MouseLeave;
            // 
            // Btn_annuler_livre
            // 
            Btn_annuler_livre.BackColor = Color.Transparent;
            Btn_annuler_livre.FlatAppearance.BorderColor = Color.FromArgb(191, 115, 48);
            Btn_annuler_livre.FlatAppearance.BorderSize = 2;
            Btn_annuler_livre.FlatStyle = FlatStyle.Flat;
            Btn_annuler_livre.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            Btn_annuler_livre.ForeColor = Color.FromArgb(191, 115, 48);
            Btn_annuler_livre.Location = new Point(454, 367);
            Btn_annuler_livre.Name = "Btn_annuler_livre";
            Btn_annuler_livre.Size = new Size(191, 38);
            Btn_annuler_livre.TabIndex = 53;
            Btn_annuler_livre.Text = "Annuler";
            Btn_annuler_livre.UseVisualStyleBackColor = false;
            Btn_annuler_livre.Click += Btn_annuler_livre_Click;
            Btn_annuler_livre.MouseEnter += Btn_annuler_livre_MouseEnter;
            Btn_annuler_livre.MouseLeave += Btn_annuler_livre_MouseLeave;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Control;
            panel1.Location = new Point(12, 98);
            panel1.Name = "panel1";
            panel1.Size = new Size(1, 307);
            panel1.TabIndex = 52;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.FromArgb(191, 115, 48);
            label12.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.White;
            label12.Location = new Point(104, 119);
            label12.Name = "label12";
            label12.Size = new Size(85, 18);
            label12.TabIndex = 51;
            label12.Text = "Code ISN :";
            // 
            // code_isn
            // 
            code_isn.BackColor = Color.FromArgb(191, 115, 48);
            code_isn.Font = new Font("Century Gothic", 11.25F);
            code_isn.ForeColor = Color.White;
            code_isn.Location = new Point(31, 150);
            code_isn.Name = "code_isn";
            code_isn.Size = new Size(221, 26);
            code_isn.TabIndex = 50;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Century Gothic", 11.25F);
            label13.Location = new Point(132, 170);
            label13.Name = "label13";
            label13.Size = new Size(0, 20);
            label13.TabIndex = 49;
            // 
            // image_livre
            // 
            image_livre.BackColor = SystemColors.AppWorkspace;
            image_livre.BackgroundImage = Properties.Resources.login_arrow_symbol_entering_back_into_a_square_icon_icons_com_73221_picsay;
            image_livre.BackgroundImageLayout = ImageLayout.Center;
            image_livre.Location = new Point(281, 94);
            image_livre.Name = "image_livre";
            image_livre.Size = new Size(100, 100);
            image_livre.TabIndex = 48;
            image_livre.TabStop = false;
            // 
            // categorie_livre
            // 
            categorie_livre.BackColor = Color.FromArgb(191, 115, 48);
            categorie_livre.FlatStyle = FlatStyle.Flat;
            categorie_livre.Font = new Font("Century Gothic", 11.25F);
            categorie_livre.ForeColor = Color.White;
            categorie_livre.FormattingEnabled = true;
            categorie_livre.Location = new Point(140, 248);
            categorie_livre.Name = "categorie_livre";
            categorie_livre.Size = new Size(264, 28);
            categorie_livre.TabIndex = 47;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.FromArgb(191, 115, 48);
            label10.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            label10.ForeColor = Color.White;
            label10.Location = new Point(31, 384);
            label10.Name = "label10";
            label10.Size = new Size(176, 18);
            label10.TabIndex = 46;
            label10.Text = "Nombre d'Exemplaire :";
            // 
            // capie_livre
            // 
            capie_livre.BackColor = Color.FromArgb(191, 115, 48);
            capie_livre.Font = new Font("Century Gothic", 11.25F);
            capie_livre.ForeColor = Color.White;
            capie_livre.Location = new Point(221, 384);
            capie_livre.Name = "capie_livre";
            capie_livre.Size = new Size(100, 26);
            capie_livre.TabIndex = 45;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Century Gothic", 11.25F);
            label11.Location = new Point(132, 383);
            label11.Name = "label11";
            label11.Size = new Size(0, 20);
            label11.TabIndex = 44;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.FromArgb(191, 115, 48);
            label8.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            label8.ForeColor = Color.White;
            label8.Location = new Point(31, 342);
            label8.Name = "label8";
            label8.Size = new Size(161, 18);
            label8.TabIndex = 43;
            label8.Text = "Date de Publication :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Century Gothic", 11.25F);
            label9.Location = new Point(132, 341);
            label9.Name = "label9";
            label9.Size = new Size(0, 20);
            label9.TabIndex = 41;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.FromArgb(191, 115, 48);
            label6.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            label6.ForeColor = Color.White;
            label6.Location = new Point(31, 299);
            label6.Name = "label6";
            label6.Size = new Size(64, 18);
            label6.TabIndex = 40;
            label6.Text = "Auteur :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(191, 115, 48);
            label4.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            label4.ForeColor = Color.White;
            label4.Location = new Point(31, 251);
            label4.Name = "label4";
            label4.Size = new Size(91, 18);
            label4.TabIndex = 38;
            label4.Text = "Categorie :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 11.25F);
            label5.Location = new Point(132, 244);
            label5.Name = "label5";
            label5.Size = new Size(0, 20);
            label5.TabIndex = 37;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(191, 115, 48);
            label3.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(31, 210);
            label3.Name = "label3";
            label3.Size = new Size(45, 18);
            label3.TabIndex = 36;
            label3.Text = "Titre :";
            // 
            // titre_livre
            // 
            titre_livre.BackColor = Color.FromArgb(191, 115, 48);
            titre_livre.BorderStyle = BorderStyle.None;
            titre_livre.Dock = DockStyle.Top;
            titre_livre.Font = new Font("Century Gothic", 11.25F);
            titre_livre.ForeColor = Color.White;
            titre_livre.Location = new Point(0, 0);
            titre_livre.Name = "titre_livre";
            titre_livre.Size = new Size(278, 19);
            titre_livre.TabIndex = 35;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 11.25F);
            label2.Location = new Point(132, 210);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 34;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(191, 115, 48);
            label1.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(312, 24);
            label1.Name = "label1";
            label1.Padding = new Padding(10);
            label1.Size = new Size(276, 43);
            label1.TabIndex = 33;
            label1.Text = "Ajouter d'un Nouveau Livre";
            // 
            // pictureBox5
            // 
            pictureBox5.BackgroundImage = (Image)resources.GetObject("pictureBox5.BackgroundImage");
            pictureBox5.Location = new Point(454, 93);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(400, 254);
            pictureBox5.TabIndex = 32;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources._463575;
            pictureBox4.Location = new Point(792, -68);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(117, 136);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 58;
            pictureBox4.TabStop = false;
            // 
            // minimise_btn
            // 
            minimise_btn.FlatAppearance.BorderSize = 0;
            minimise_btn.FlatAppearance.MouseDownBackColor = SystemColors.ButtonFace;
            minimise_btn.FlatAppearance.MouseOverBackColor = SystemColors.ButtonFace;
            minimise_btn.FlatStyle = FlatStyle.Flat;
            minimise_btn.Image = (Image)resources.GetObject("minimise_btn.Image");
            minimise_btn.Location = new Point(816, 2);
            minimise_btn.Name = "minimise_btn";
            minimise_btn.Size = new Size(28, 28);
            minimise_btn.TabIndex = 60;
            minimise_btn.UseVisualStyleBackColor = true;
            minimise_btn.Click += minimise_btn_Click;
            // 
            // quite
            // 
            quite.FlatAppearance.BorderSize = 0;
            quite.FlatAppearance.MouseDownBackColor = SystemColors.AppWorkspace;
            quite.FlatAppearance.MouseOverBackColor = SystemColors.AppWorkspace;
            quite.FlatStyle = FlatStyle.Flat;
            quite.Image = (Image)resources.GetObject("quite.Image");
            quite.Location = new Point(847, 2);
            quite.Name = "quite";
            quite.Size = new Size(28, 28);
            quite.TabIndex = 59;
            quite.UseVisualStyleBackColor = true;
            quite.Click += quite_Click;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 10;
            // 
            // fond_boxtext
            // 
            fond_boxtext.BackColor = Color.Transparent;
            fond_boxtext.Controls.Add(titre_livre);
            fond_boxtext.Location = new Point(132, 208);
            fond_boxtext.Name = "fond_boxtext";
            fond_boxtext.Size = new Size(278, 20);
            fond_boxtext.TabIndex = 61;
            // 
            // fond2
            // 
            fond2.BackColor = Color.Transparent;
            fond2.Controls.Add(auteur_livre);
            fond2.Location = new Point(104, 299);
            fond2.Name = "fond2";
            fond2.Size = new Size(278, 20);
            fond2.TabIndex = 62;
            // 
            // auteur_livre
            // 
            auteur_livre.BackColor = Color.FromArgb(191, 115, 48);
            auteur_livre.BorderStyle = BorderStyle.None;
            auteur_livre.Dock = DockStyle.Fill;
            auteur_livre.Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            auteur_livre.ForeColor = Color.White;
            auteur_livre.Location = new Point(0, 0);
            auteur_livre.Name = "auteur_livre";
            auteur_livre.Size = new Size(278, 19);
            auteur_livre.TabIndex = 63;
            // 
            // fenetreAjouteLivre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(877, 469);
            Controls.Add(fond2);
            Controls.Add(fond_boxtext);
            Controls.Add(minimise_btn);
            Controls.Add(quite);
            Controls.Add(pictureBox4);
            Controls.Add(btn_affiche_livre);
            Controls.Add(pictureBox3);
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
            Controls.Add(label9);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox5);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            MaximizeBox = false;
            Name = "fenetreAjouteLivre";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "fenetreAjouteLivre";
            Load += fenetreAjouteLivre_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)image_livre).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            fond_boxtext.ResumeLayout(false);
            fond_boxtext.PerformLayout();
            fond2.ResumeLayout(false);
            fond2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Button btn_affiche_livre;
        private PictureBox pictureBox3;
        private Button btn_ajout_livre;
        private Button Btn_annuler_livre;
        private Panel panel1;
        private Label label12;
        private TextBox code_isn;
        private Label label13;
        private PictureBox image_livre;
        private ComboBox categorie_livre;
        private Label label10;
        private TextBox capie_livre;
        private Label label11;
        private Label label8;
        private TextBox datePub_livre1;
        private Label label9;
        private Label label6;
        private Label label4;
        private Label label5;
        private Label label3;
        private TextBox titre_livre;
        private Label label2;
        private Label label1;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private Button minimise_btn;
        private Button quite;
        private System.Windows.Forms.Timer timer1;
        private Panel fond_boxtext;
        private Panel fond2;
        private TextBox auteur_livre;
        //private DateTimePicker datePub_livre1;
        //private TextBox Auteur_livre;
    }
}