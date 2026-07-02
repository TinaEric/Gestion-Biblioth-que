namespace GestionBibliotheque
{
    partial class seconnecter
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(seconnecter));
            quite = new Button();
            label2 = new Label();
            nom_seconnecter = new TextBox();
            mdp_seconnecter = new TextBox();
            btn_seconnecter = new Button();
            label5 = new Label();
            btn_inscrire = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            pictureBox2 = new PictureBox();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            vueMdp = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            btn_sinscrire = new Button();
            minimise_btn = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)vueMdp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // quite
            // 
            quite.FlatAppearance.BorderSize = 0;
            quite.FlatAppearance.MouseDownBackColor = SystemColors.ButtonFace;
            quite.FlatAppearance.MouseOverBackColor = SystemColors.ButtonFace;
            quite.FlatStyle = FlatStyle.Flat;
            quite.Image = (Image)resources.GetObject("quite.Image");
            quite.Location = new Point(557, 2);
            quite.Name = "quite";
            quite.Size = new Size(27, 28);
            quite.TabIndex = 16;
            quite.UseVisualStyleBackColor = true;
            quite.Click += quite_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(191, 115, 48);
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Freestyle Script", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(127, 46);
            label2.Name = "label2";
            label2.Size = new Size(140, 44);
            label2.TabIndex = 1;
            label2.Text = "Se connecter";
            // 
            // nom_seconnecter
            // 
            nom_seconnecter.Cursor = Cursors.IBeam;
            nom_seconnecter.Font = new Font("Century Gothic", 9.75F);
            nom_seconnecter.Location = new Point(51, 4);
            nom_seconnecter.Multiline = true;
            nom_seconnecter.Name = "nom_seconnecter";
            nom_seconnecter.Size = new Size(188, 33);
            nom_seconnecter.TabIndex = 4;
            nom_seconnecter.TextChanged += nom_seconnecter_TextChanged;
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
            btn_seconnecter.Location = new Point(340, 239);
            btn_seconnecter.Name = "btn_seconnecter";
            btn_seconnecter.Size = new Size(239, 32);
            btn_seconnecter.TabIndex = 7;
            btn_seconnecter.Text = "se connecter";
            btn_seconnecter.UseVisualStyleBackColor = false;
            btn_seconnecter.Click += btn_seconnecter_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 8.25F);
            label5.ForeColor = SystemColors.ControlText;
            label5.Location = new Point(173, 301);
            label5.Name = "label5";
            label5.Size = new Size(99, 16);
            label5.TabIndex = 8;
            label5.Text = "Créer un compte";
            // 
            // btn_inscrire
            // 
            btn_inscrire.BackColor = Color.FromArgb(82, 37, 33);
            btn_inscrire.BackgroundImageLayout = ImageLayout.None;
            btn_inscrire.Cursor = Cursors.Hand;
            btn_inscrire.FlatAppearance.MouseDownBackColor = Color.FromArgb(54, 12, 8);
            btn_inscrire.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 12, 8);
            btn_inscrire.FlatStyle = FlatStyle.Popup;
            btn_inscrire.Font = new Font("Century Gothic", 11.25F);
            btn_inscrire.ForeColor = Color.White;
            btn_inscrire.Location = new Point(284, 372);
            btn_inscrire.Name = "btn_inscrire";
            btn_inscrire.Size = new Size(284, 36);
            btn_inscrire.TabIndex = 9;
            btn_inscrire.Text = "S'inscrire";
            btn_inscrire.UseVisualStyleBackColor = false;
            btn_inscrire.Click += btn_inscrire_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.FromArgb(191, 115, 48);
            flowLayoutPanel1.Location = new Point(387, 302);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(150, 1);
            flowLayoutPanel1.TabIndex = 11;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.cercle__1_;
            pictureBox2.Location = new Point(-103, -35);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(420, 432);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 28;
            pictureBox2.TabStop = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(nom_seconnecter);
            panel1.Location = new Point(337, 105);
            panel1.Name = "panel1";
            panel1.Size = new Size(242, 39);
            panel1.TabIndex = 29;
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
            // panel2
            // 
            panel2.Controls.Add(vueMdp);
            panel2.Controls.Add(pictureBox3);
            panel2.Controls.Add(mdp_seconnecter);
            panel2.Location = new Point(337, 167);
            panel2.Name = "panel2";
            panel2.Size = new Size(242, 39);
            panel2.TabIndex = 31;
            // 
            // vueMdp
            // 
            vueMdp.Cursor = Cursors.Hand;
            vueMdp.Image = (Image)resources.GetObject("vueMdp.Image");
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
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.FromArgb(191, 115, 48);
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(33, 123);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(132, 118);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 33;
            pictureBox4.TabStop = false;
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
            btn_sinscrire.Location = new Point(88, 320);
            btn_sinscrire.Name = "btn_sinscrire";
            btn_sinscrire.Size = new Size(134, 29);
            btn_sinscrire.TabIndex = 36;
            btn_sinscrire.Text = "Créer compte";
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
            minimise_btn.Location = new Point(530, 2);
            minimise_btn.Name = "minimise_btn";
            minimise_btn.Size = new Size(23, 28);
            minimise_btn.TabIndex = 37;
            minimise_btn.UseVisualStyleBackColor = true;
            minimise_btn.Click += minimise_btn_Click;
            // 
            // seconnecter
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(591, 362);
            Controls.Add(minimise_btn);
            Controls.Add(btn_sinscrire);
            Controls.Add(label2);
            Controls.Add(pictureBox4);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(pictureBox2);
            Controls.Add(quite);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(btn_inscrire);
            Controls.Add(label5);
            Controls.Add(btn_seconnecter);
            Font = new Font("Century Gothic", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "seconnecter";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "seconnecter";
            Load += seconnecter_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)vueMdp).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private TextBox nom_seconnecter;
        private TextBox mdp_seconnecter;
        private Button btn_seconnecter;
        private Label label5;
        private Button btn_inscrire;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button quite;
        private PictureBox pictureBox2;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Panel panel2;
        private PictureBox pictureBox3;
        private PictureBox vueMdp;
        private PictureBox pictureBox4;
        private Label label3;
        private Button btn_sinscrire;
        private Button minimise_btn;
    }
}