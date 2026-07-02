namespace GestionBibliotheque.Adherents
{
    partial class boxAdherent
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
            pictureBox2 = new PictureBox();
            panel3 = new Panel();
            emailLabel = new Label();
            panel2 = new Panel();
            nomLabel = new Label();
            numero = new Label();
            panel1 = new Panel();
            intere = new PictureBox();
            ID_Membre = new Label();
            scrol2 = new Panel();
            scrol = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)intere).BeginInit();
            SuspendLayout();
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = Properties.Resources.verified_social_media_logo_checkmark_badge_label_icon_197349;
            pictureBox2.Location = new Point(13, 2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(77, 57);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 12;
            pictureBox2.TabStop = false;
            pictureBox2.Click += BoxAdherent_Click;
            pictureBox2.MouseEnter += BoxAdherent_MouseEnter;
            pictureBox2.MouseLeave += BoxAdherent_MouseLeave;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Gray;
            panel3.Location = new Point(92, 7);
            panel3.Name = "panel3";
            panel3.Size = new Size(1, 50);
            panel3.TabIndex = 14;
            panel3.Click += BoxAdherent_Click;
            // 
            // emailLabel
            // 
            emailLabel.AutoSize = true;
            emailLabel.BackColor = Color.Transparent;
            emailLabel.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            emailLabel.ForeColor = Color.Gray;
            emailLabel.Location = new Point(96, 27);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(85, 13);
            emailLabel.TabIndex = 11;
            emailLabel.Text = "em@gmail.com";
            emailLabel.Click += BoxAdherent_Click;
            emailLabel.MouseEnter += BoxAdherent_MouseEnter;
            emailLabel.MouseLeave += BoxAdherent_MouseLeave;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Transparent;
            panel2.Controls.Add(nomLabel);
            panel2.Location = new Point(96, 6);
            panel2.Name = "panel2";
            panel2.Size = new Size(162, 22);
            panel2.TabIndex = 9;
            panel2.Click += BoxAdherent_Click;
            // 
            // nomLabel
            // 
            nomLabel.AutoSize = true;
            nomLabel.BackColor = Color.Transparent;
            nomLabel.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            nomLabel.ForeColor = Color.Black;
            nomLabel.Location = new Point(4, 3);
            nomLabel.Name = "nomLabel";
            nomLabel.Size = new Size(123, 16);
            nomLabel.TabIndex = 1;
            nomLabel.Text = "Victor Emmanuel";
            nomLabel.Click += BoxAdherent_Click;
            nomLabel.MouseEnter += BoxAdherent_MouseEnter;
            nomLabel.MouseLeave += BoxAdherent_MouseLeave;
            // 
            // numero
            // 
            numero.AutoSize = true;
            numero.BackColor = Color.Transparent;
            numero.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numero.ForeColor = Color.Gray;
            numero.Location = new Point(97, 41);
            numero.Name = "numero";
            numero.Size = new Size(67, 13);
            numero.TabIndex = 17;
            numero.Text = "0340903126";
            numero.Click += BoxAdherent_Click;
            numero.MouseEnter += BoxAdherent_MouseEnter;
            numero.MouseLeave += BoxAdherent_MouseLeave;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(250, 250, 250);
            panel1.Controls.Add(intere);
            panel1.Controls.Add(ID_Membre);
            panel1.Controls.Add(scrol2);
            panel1.Controls.Add(scrol);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(numero);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(emailLabel);
            panel1.Controls.Add(pictureBox2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(331, 62);
            panel1.TabIndex = 18;
            panel1.Click += BoxAdherent_Click;
            panel1.Paint += panel1_Paint;
            panel1.MouseEnter += BoxAdherent_MouseEnter;
            panel1.MouseLeave += BoxAdherent_MouseLeave;
            // 
            // intere
            // 
            intere.Image = Properties.Resources.termine;
            intere.Location = new Point(274, 1);
            intere.Name = "intere";
            intere.Size = new Size(51, 40);
            intere.SizeMode = PictureBoxSizeMode.Zoom;
            intere.TabIndex = 21;
            intere.TabStop = false;
            intere.Click += BoxAdherent_Click;
            // 
            // ID_Membre
            // 
            ID_Membre.AutoSize = true;
            ID_Membre.ForeColor = Color.Gray;
            ID_Membre.Location = new Point(244, 44);
            ID_Membre.Name = "ID_Membre";
            ID_Membre.Size = new Size(77, 15);
            ID_Membre.TabIndex = 20;
            ID_Membre.Text = "M9999-L9999";
            ID_Membre.Click += BoxAdherent_Click;
            ID_Membre.MouseEnter += BoxAdherent_MouseEnter;
            ID_Membre.MouseLeave += BoxAdherent_MouseLeave;
            // 
            // scrol2
            // 
            scrol2.BackColor = Color.FromArgb(191, 115, 48);
            scrol2.Location = new Point(328, 0);
            scrol2.Name = "scrol2";
            scrol2.Size = new Size(3, 62);
            scrol2.TabIndex = 19;
            scrol2.Visible = false;
            scrol2.MouseEnter += BoxAdherent_MouseEnter;
            scrol2.MouseLeave += BoxAdherent_MouseLeave;
            // 
            // scrol
            // 
            scrol.BackColor = Color.FromArgb(191, 115, 48);
            scrol.Location = new Point(0, 0);
            scrol.Name = "scrol";
            scrol.Size = new Size(3, 62);
            scrol.TabIndex = 18;
            scrol.Visible = false;
            scrol.MouseEnter += BoxAdherent_MouseEnter;
            scrol.MouseLeave += BoxAdherent_MouseLeave;
            // 
            // boxAdherent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 250, 250);
            Controls.Add(panel1);
            Name = "boxAdherent";
            Size = new Size(331, 62);
            Load += boxAdherent_Load;
            Click += BoxAdherent_Click;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)intere).EndInit();
            ResumeLayout(false);
        }

        #endregion

        public PictureBox pictureBox2;
        public Panel panel3;
        public Label emailLabel;
        public Panel panel2;
        public Label nomLabel;
        public Label numero;
        public Panel panel1;
        public Panel scrol;
        public Panel scrol2;
        public Panel scrol1;
        public Label ID_Membre;
        public PictureBox intere;
    }
}
