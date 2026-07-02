namespace GestionBibliotheque
{
    partial class sinscrire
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(sinscrire));
            btn_enregistre = new Button();
            mdp_sinscrire = new TextBox();
            nom_sinscrire = new TextBox();
            email_sinscrire = new TextBox();
            admin = new RadioButton();
            biblio = new RadioButton();
            pictureBox4 = new PictureBox();
            pictureBox2 = new PictureBox();
            panel2 = new Panel();
            vueMdp = new PictureBox();
            pictureBox3 = new PictureBox();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            panel3 = new Panel();
            pictureBox5 = new PictureBox();
            minimise_btn = new Button();
            quite = new Button();
            label2 = new Label();
            btn_sinscrire = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)vueMdp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            SuspendLayout();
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
            btn_enregistre.Location = new Point(337, 283);
            btn_enregistre.Name = "btn_enregistre";
            btn_enregistre.Size = new Size(239, 32);
            btn_enregistre.TabIndex = 19;
            btn_enregistre.Text = "Enregistrer";
            btn_enregistre.UseVisualStyleBackColor = false;
            btn_enregistre.Click += btn_enregistre_Click;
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
            // admin
            // 
            admin.AutoSize = true;
            admin.Cursor = Cursors.Hand;
            admin.Font = new Font("Century Gothic", 9F);
            admin.Location = new Point(343, 244);
            admin.Name = "admin";
            admin.Size = new Size(113, 21);
            admin.TabIndex = 24;
            admin.TabStop = true;
            admin.Text = "Administrateur";
            admin.UseVisualStyleBackColor = true;
            // 
            // biblio
            // 
            biblio.AutoSize = true;
            biblio.Cursor = Cursors.Hand;
            biblio.Font = new Font("Century Gothic", 9F);
            biblio.Location = new Point(474, 244);
            biblio.Name = "biblio";
            biblio.Size = new Size(109, 21);
            biblio.TabIndex = 25;
            biblio.TabStop = true;
            biblio.Text = "Bibliothècaire";
            biblio.UseVisualStyleBackColor = true;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.FromArgb(191, 115, 48);
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(34, 123);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(132, 118);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 39;
            pictureBox4.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.cercle__1_;
            pictureBox2.Location = new Point(-102, -35);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(420, 432);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 38;
            pictureBox2.TabStop = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(vueMdp);
            panel2.Controls.Add(pictureBox3);
            panel2.Controls.Add(mdp_sinscrire);
            panel2.Location = new Point(337, 193);
            panel2.Name = "panel2";
            panel2.Size = new Size(242, 39);
            panel2.TabIndex = 41;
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
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(nom_sinscrire);
            panel1.Location = new Point(337, 80);
            panel1.Name = "panel1";
            panel1.Size = new Size(242, 39);
            panel1.TabIndex = 40;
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
            // panel3
            // 
            panel3.Controls.Add(pictureBox5);
            panel3.Controls.Add(email_sinscrire);
            panel3.Location = new Point(337, 137);
            panel3.Name = "panel3";
            panel3.Size = new Size(242, 39);
            panel3.TabIndex = 41;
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
            // minimise_btn
            // 
            minimise_btn.FlatAppearance.BorderSize = 0;
            minimise_btn.FlatAppearance.MouseDownBackColor = SystemColors.ButtonFace;
            minimise_btn.FlatAppearance.MouseOverBackColor = SystemColors.ButtonFace;
            minimise_btn.FlatStyle = FlatStyle.Flat;
            minimise_btn.Image = (Image)resources.GetObject("minimise_btn.Image");
            minimise_btn.Location = new Point(525, 2);
            minimise_btn.Name = "minimise_btn";
            minimise_btn.Size = new Size(28, 28);
            minimise_btn.TabIndex = 43;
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
            quite.Location = new Point(556, 2);
            quite.Name = "quite";
            quite.Size = new Size(28, 28);
            quite.TabIndex = 42;
            quite.UseVisualStyleBackColor = true;
            quite.Click += quite_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(191, 115, 48);
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Freestyle Script", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(149, 35);
            label2.Name = "label2";
            label2.Size = new Size(109, 44);
            label2.TabIndex = 44;
            label2.Text = "S'inscrire";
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
            btn_sinscrire.Location = new Point(13, 320);
            btn_sinscrire.Name = "btn_sinscrire";
            btn_sinscrire.Size = new Size(90, 29);
            btn_sinscrire.TabIndex = 45;
            btn_sinscrire.Text = "Retour";
            btn_sinscrire.TextAlign = ContentAlignment.MiddleRight;
            btn_sinscrire.UseVisualStyleBackColor = false;
            btn_sinscrire.Click += btn_sinscrire_Click;
            // 
            // sinscrire
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(591, 362);
            Controls.Add(btn_sinscrire);
            Controls.Add(label2);
            Controls.Add(minimise_btn);
            Controls.Add(quite);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox2);
            Controls.Add(biblio);
            Controls.Add(admin);
            Controls.Add(btn_enregistre);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "sinscrire";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "sinscrire";
            Load += sinscrire_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)vueMdp).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btn_enregistre;
        private TextBox mdp_sinscrire;
        private TextBox nom_sinscrire;
        private TextBox email_sinscrire;
        private RadioButton admin;
        private RadioButton biblio;
        private PictureBox pictureBox4;
        private PictureBox pictureBox2;
        private Panel panel2;
        private PictureBox vueMdp;
        private PictureBox pictureBox3;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Panel panel3;
        private PictureBox pictureBox5;
        private Button minimise_btn;
        private Button quite;
        private Label label2;
        private Button btn_sinscrire;
    }
}