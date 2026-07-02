namespace GestionBibliotheque
{
    partial class sedeconnecter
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(sedeconnecter));
            btn_sinscrire = new Button();
            label2 = new Label();
            pictureBox4 = new PictureBox();
            panel2 = new Panel();
            vueMdp = new PictureBox();
            pictureBox3 = new PictureBox();
            mdp_seconnecter = new TextBox();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            nom_seconnecter = new TextBox();
            pictureBox5 = new PictureBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btn_seconnecter = new Button();
            minimise_btn = new Button();
            quite = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)vueMdp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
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
            btn_sinscrire.Location = new Point(52, 293);
            btn_sinscrire.Name = "btn_sinscrire";
            btn_sinscrire.Size = new Size(134, 29);
            btn_sinscrire.TabIndex = 45;
            btn_sinscrire.Text = "Créer compte";
            btn_sinscrire.TextAlign = ContentAlignment.MiddleRight;
            btn_sinscrire.UseVisualStyleBackColor = false;
            btn_sinscrire.Click += btn_sinscrire_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(191, 115, 48);
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Freestyle Script", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(113, 22);
            label2.Name = "label2";
            label2.Size = new Size(159, 44);
            label2.TabIndex = 37;
            label2.Text = "Se deconnecter";
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.FromArgb(191, 115, 48);
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(82, 109);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(132, 118);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 44;
            pictureBox4.TabStop = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(vueMdp);
            panel2.Controls.Add(pictureBox3);
            panel2.Controls.Add(mdp_seconnecter);
            panel2.Location = new Point(304, 154);
            panel2.Name = "panel2";
            panel2.Size = new Size(242, 39);
            panel2.TabIndex = 43;
            // 
            // vueMdp
            // 
            vueMdp.BackColor = Color.White;
            vueMdp.Cursor = Cursors.Hand;
            vueMdp.Image = Properties.Resources.oeil_croise;
            vueMdp.Location = new Point(211, 9);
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
            pictureBox3.Location = new Point(0, 3);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(46, 36);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 30;
            pictureBox3.TabStop = false;
            // 
            // mdp_seconnecter
            // 
            mdp_seconnecter.Cursor = Cursors.IBeam;
            mdp_seconnecter.Font = new Font("Century Gothic", 9.75F);
            mdp_seconnecter.Location = new Point(52, 3);
            mdp_seconnecter.Multiline = true;
            mdp_seconnecter.Name = "mdp_seconnecter";
            mdp_seconnecter.PasswordChar = '*';
            mdp_seconnecter.Size = new Size(188, 33);
            mdp_seconnecter.TabIndex = 6;
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(nom_seconnecter);
            panel1.Location = new Point(304, 92);
            panel1.Name = "panel1";
            panel1.Size = new Size(242, 39);
            panel1.TabIndex = 42;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.utilisateur;
            pictureBox1.Location = new Point(3, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(46, 39);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 30;
            pictureBox1.TabStop = false;
            // 
            // nom_seconnecter
            // 
            nom_seconnecter.Cursor = Cursors.IBeam;
            nom_seconnecter.Font = new Font("Century Gothic", 9.75F);
            nom_seconnecter.Location = new Point(55, 4);
            nom_seconnecter.Multiline = true;
            nom_seconnecter.Name = "nom_seconnecter";
            nom_seconnecter.Size = new Size(188, 33);
            nom_seconnecter.TabIndex = 4;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.cercle__1_;
            pictureBox5.Location = new Point(-153, -54);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(435, 464);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 41;
            pictureBox5.TabStop = false;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.FromArgb(191, 115, 48);
            flowLayoutPanel1.Location = new Point(354, 289);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(150, 1);
            flowLayoutPanel1.TabIndex = 40;
            // 
            // btn_seconnecter
            // 
            btn_seconnecter.BackColor = Color.FromArgb(191, 115, 48);
            btn_seconnecter.BackgroundImageLayout = ImageLayout.None;
            btn_seconnecter.Cursor = Cursors.Hand;
            btn_seconnecter.FlatAppearance.BorderColor = Color.FromArgb(191, 115, 48);
            btn_seconnecter.FlatAppearance.BorderSize = 0;
            btn_seconnecter.FlatAppearance.MouseDownBackColor = Color.FromArgb(161, 97, 40);
            btn_seconnecter.FlatAppearance.MouseOverBackColor = Color.FromArgb(161, 97, 40);
            btn_seconnecter.FlatStyle = FlatStyle.Flat;
            btn_seconnecter.Font = new Font("Century Gothic", 11.25F);
            btn_seconnecter.ForeColor = Color.White;
            btn_seconnecter.Location = new Point(307, 226);
            btn_seconnecter.Name = "btn_seconnecter";
            btn_seconnecter.Size = new Size(239, 32);
            btn_seconnecter.TabIndex = 38;
            btn_seconnecter.Text = "se connecter";
            btn_seconnecter.UseVisualStyleBackColor = false;
            btn_seconnecter.Click += btn_seconnecter_Click;
            // 
            // minimise_btn
            // 
            minimise_btn.FlatAppearance.BorderSize = 0;
            minimise_btn.FlatAppearance.MouseDownBackColor = SystemColors.ButtonFace;
            minimise_btn.FlatAppearance.MouseOverBackColor = SystemColors.ButtonFace;
            minimise_btn.FlatStyle = FlatStyle.Flat;
            minimise_btn.Image = (Image)resources.GetObject("minimise_btn.Image");
            minimise_btn.Location = new Point(515, 3);
            minimise_btn.Name = "minimise_btn";
            minimise_btn.Size = new Size(31, 28);
            minimise_btn.TabIndex = 47;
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
            quite.Location = new Point(544, 3);
            quite.Name = "quite";
            quite.Size = new Size(35, 28);
            quite.TabIndex = 46;
            quite.UseVisualStyleBackColor = true;
            quite.Click += quite_Click;
            // 
            // sedeconnecter
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(591, 362);
            Controls.Add(minimise_btn);
            Controls.Add(quite);
            Controls.Add(btn_sinscrire);
            Controls.Add(pictureBox4);
            Controls.Add(label2);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(pictureBox5);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(btn_seconnecter);
            FormBorderStyle = FormBorderStyle.None;
            Name = "sedeconnecter";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "sedeconnecter";
            Load += sedeconnecter_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)vueMdp).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btn_sinscrire;
        private Label label2;
        private PictureBox pictureBox4;
        private Panel panel2;
        private PictureBox vueMdp;
        private PictureBox pictureBox3;
        private TextBox mdp_seconnecter;
        private Panel panel1;
        private PictureBox pictureBox1;
        private TextBox nom_seconnecter;
        private PictureBox pictureBox5;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button btn_seconnecter;
        private Button minimise_btn;
        private Button quite;
    }
}