namespace GestionBibliotheque.Deconnecter
{
    partial class sinscrireDeco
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(sinscrireDeco));
            btn_sinscrire = new Button();
            minimise_btn = new Button();
            quite = new Button();
            pictureBox5 = new PictureBox();
            panel3 = new Panel();
            email_sinscrire = new TextBox();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            panel1 = new Panel();
            nom_sinscrire = new TextBox();
            vueMdp = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            biblio = new RadioButton();
            admin = new RadioButton();
            mdp_sinscrire = new TextBox();
            panel2 = new Panel();
            btn_enregistre = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)vueMdp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btn_sinscrire
            // 
            btn_sinscrire.BackColor = Color.FromArgb(191, 115, 48);
            btn_sinscrire.Cursor = Cursors.Hand;
            btn_sinscrire.FlatAppearance.BorderSize = 0;
            btn_sinscrire.FlatAppearance.MouseDownBackColor = Color.FromArgb(168, 102, 42);
            btn_sinscrire.FlatAppearance.MouseOverBackColor = Color.FromArgb(168, 102, 42);
            btn_sinscrire.FlatStyle = FlatStyle.Flat;
            btn_sinscrire.Font = new Font("Comic Sans MS", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_sinscrire.ForeColor = Color.White;
            btn_sinscrire.Image = (Image)resources.GetObject("btn_sinscrire.Image");
            btn_sinscrire.ImageAlign = ContentAlignment.MiddleLeft;
            btn_sinscrire.Location = new Point(13, 323);
            btn_sinscrire.Name = "btn_sinscrire";
            btn_sinscrire.Size = new Size(90, 29);
            btn_sinscrire.TabIndex = 57;
            btn_sinscrire.Text = "Retour";
            btn_sinscrire.TextAlign = ContentAlignment.MiddleRight;
            btn_sinscrire.UseVisualStyleBackColor = false;
            btn_sinscrire.Click += btn_sinscrire_Click;
            // 
            // minimise_btn
            // 
            minimise_btn.FlatAppearance.BorderSize = 0;
            minimise_btn.FlatAppearance.MouseDownBackColor = SystemColors.ButtonFace;
            minimise_btn.FlatAppearance.MouseOverBackColor = SystemColors.ButtonFace;
            minimise_btn.FlatStyle = FlatStyle.Flat;
            minimise_btn.Image = (Image)resources.GetObject("minimise_btn.Image");
            minimise_btn.Location = new Point(525, 5);
            minimise_btn.Name = "minimise_btn";
            minimise_btn.Size = new Size(28, 28);
            minimise_btn.TabIndex = 55;
            minimise_btn.UseVisualStyleBackColor = true;
            minimise_btn.Click += minimise_btn_Click;
            // 
            // quite
            // 
            quite.FlatAppearance.BorderSize = 0;
            quite.FlatAppearance.MouseDownBackColor = SystemColors.ButtonFace;
            quite.FlatAppearance.MouseOverBackColor = SystemColors.ButtonFace;
            quite.FlatStyle = FlatStyle.Flat;
            quite.Image = (Image)resources.GetObject("quite.Image");
            quite.Location = new Point(556, 5);
            quite.Name = "quite";
            quite.Size = new Size(28, 28);
            quite.TabIndex = 54;
            quite.UseVisualStyleBackColor = true;
            quite.Click += quite_Click_1;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(0, 0);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(46, 39);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 30;
            pictureBox5.TabStop = false;
            // 
            // panel3
            // 
            panel3.Controls.Add(pictureBox5);
            panel3.Controls.Add(email_sinscrire);
            panel3.Location = new Point(337, 140);
            panel3.Name = "panel3";
            panel3.Size = new Size(242, 39);
            panel3.TabIndex = 52;
            // 
            // email_sinscrire
            // 
            email_sinscrire.Cursor = Cursors.IBeam;
            email_sinscrire.Font = new Font("Century Gothic", 9.75F);
            email_sinscrire.Location = new Point(50, 3);
            email_sinscrire.Multiline = true;
            email_sinscrire.Name = "email_sinscrire";
            email_sinscrire.Size = new Size(188, 33);
            email_sinscrire.TabIndex = 22;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.utilisateur;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(46, 39);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 30;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(191, 115, 48);
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Freestyle Script", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(149, 38);
            label2.Name = "label2";
            label2.Size = new Size(109, 44);
            label2.TabIndex = 56;
            label2.Text = "S'inscrire";
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(nom_sinscrire);
            panel1.Location = new Point(337, 83);
            panel1.Name = "panel1";
            panel1.Size = new Size(242, 39);
            panel1.TabIndex = 51;
            // 
            // nom_sinscrire
            // 
            nom_sinscrire.Cursor = Cursors.IBeam;
            nom_sinscrire.Font = new Font("Century Gothic", 9.75F);
            nom_sinscrire.Location = new Point(50, 3);
            nom_sinscrire.Multiline = true;
            nom_sinscrire.Name = "nom_sinscrire";
            nom_sinscrire.Size = new Size(188, 33);
            nom_sinscrire.TabIndex = 14;
            // 
            // vueMdp
            // 
            vueMdp.Cursor = Cursors.Hand;
            vueMdp.Image = (Image)resources.GetObject("vueMdp.Image");
            vueMdp.Location = new Point(208, 10);
            vueMdp.Name = "vueMdp";
            vueMdp.Size = new Size(26, 19);
            vueMdp.SizeMode = PictureBoxSizeMode.Zoom;
            vueMdp.TabIndex = 31;
            vueMdp.TabStop = false;
            vueMdp.Click += vueMdp_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.cercle__1_;
            pictureBox2.Location = new Point(-102, -32);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(420, 432);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 49;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(0, 2);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(46, 36);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 30;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.FromArgb(191, 115, 48);
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(34, 126);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(173, 127);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 50;
            pictureBox4.TabStop = false;
            // 
            // biblio
            // 
            biblio.AutoSize = true;
            biblio.Cursor = Cursors.Hand;
            biblio.Font = new Font("Century Gothic", 9F);
            biblio.Location = new Point(474, 247);
            biblio.Name = "biblio";
            biblio.Size = new Size(109, 21);
            biblio.TabIndex = 48;
            biblio.TabStop = true;
            biblio.Text = "Bibliothècaire";
            biblio.UseVisualStyleBackColor = true;
            // 
            // admin
            // 
            admin.AutoSize = true;
            admin.Cursor = Cursors.Hand;
            admin.Font = new Font("Century Gothic", 9F);
            admin.Location = new Point(343, 247);
            admin.Name = "admin";
            admin.Size = new Size(113, 21);
            admin.TabIndex = 47;
            admin.TabStop = true;
            admin.Text = "Administrateur";
            admin.UseVisualStyleBackColor = true;
            // 
            // mdp_sinscrire
            // 
            mdp_sinscrire.Cursor = Cursors.IBeam;
            mdp_sinscrire.Font = new Font("Century Gothic", 9.75F);
            mdp_sinscrire.Location = new Point(50, 3);
            mdp_sinscrire.Multiline = true;
            mdp_sinscrire.Name = "mdp_sinscrire";
            mdp_sinscrire.PasswordChar = '*';
            mdp_sinscrire.Size = new Size(188, 33);
            mdp_sinscrire.TabIndex = 16;
            // 
            // panel2
            // 
            panel2.Controls.Add(vueMdp);
            panel2.Controls.Add(pictureBox3);
            panel2.Controls.Add(mdp_sinscrire);
            panel2.Location = new Point(337, 196);
            panel2.Name = "panel2";
            panel2.Size = new Size(242, 39);
            panel2.TabIndex = 53;
            // 
            // btn_enregistre
            // 
            btn_enregistre.BackColor = Color.FromArgb(191, 115, 48);
            btn_enregistre.BackgroundImageLayout = ImageLayout.None;
            btn_enregistre.Cursor = Cursors.Hand;
            btn_enregistre.FlatAppearance.BorderColor = Color.FromArgb(191, 115, 48);
            btn_enregistre.FlatAppearance.BorderSize = 0;
            btn_enregistre.FlatAppearance.MouseDownBackColor = Color.FromArgb(161, 97, 40);
            btn_enregistre.FlatAppearance.MouseOverBackColor = Color.FromArgb(161, 97, 40);
            btn_enregistre.FlatStyle = FlatStyle.Flat;
            btn_enregistre.Font = new Font("Century Gothic", 9.75F);
            btn_enregistre.ForeColor = Color.White;
            btn_enregistre.Location = new Point(337, 286);
            btn_enregistre.Name = "btn_enregistre";
            btn_enregistre.Size = new Size(239, 32);
            btn_enregistre.TabIndex = 46;
            btn_enregistre.Text = "Enregistrer";
            btn_enregistre.UseVisualStyleBackColor = false;
            btn_enregistre.Click += btn_enregistre_Click;
            // 
            // sinscrireDeco
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(591, 362);
            Controls.Add(pictureBox4);
            Controls.Add(btn_sinscrire);
            Controls.Add(minimise_btn);
            Controls.Add(quite);
            Controls.Add(panel3);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(pictureBox2);
            Controls.Add(biblio);
            Controls.Add(admin);
            Controls.Add(panel2);
            Controls.Add(btn_enregistre);
            FormBorderStyle = FormBorderStyle.None;
            Name = "sinscrireDeco";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "sinscrireDeco";
            Load += sinscrireDeco_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)vueMdp).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_sinscrire;
        private Button minimise_btn;
        private Button quite;
        private PictureBox pictureBox5;
        private Panel panel3;
        private TextBox email_sinscrire;
        private PictureBox pictureBox1;
        private Label label2;
        private Panel panel1;
        private TextBox nom_sinscrire;
        private PictureBox vueMdp;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private RadioButton biblio;
        private RadioButton admin;
        private TextBox mdp_sinscrire;
        private Panel panel2;
        private Button btn_enregistre;
    }
}