namespace GestionBibliotheque.composant
{
    partial class boxlivre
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
            stat = new PictureBox();
            scrol1 = new Panel();
            scrol = new Panel();
            pictureBox2 = new PictureBox();
            panel3 = new Panel();
            dateLabel = new Label();
            auteurLabel = new Label();
            photoLabel = new PictureBox();
            panel2 = new Panel();
            titreLabel = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)stat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)photoLabel).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(250, 250, 250);
            panel1.Controls.Add(stat);
            panel1.Controls.Add(scrol1);
            panel1.Controls.Add(scrol);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(dateLabel);
            panel1.Controls.Add(auteurLabel);
            panel1.Controls.Add(photoLabel);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(331, 75);
            panel1.TabIndex = 0;
            panel1.Click += Boxlivre_Click;
            panel1.MouseEnter += Boxlivre_MouseEnter;
            panel1.MouseLeave += Boxlivre_MouseLeave;
            // 
            // stat
            // 
            stat.BackColor = Color.Transparent;
            stat.Image = Properties.Resources.verifie__1_;
            stat.Location = new Point(305, 57);
            stat.Name = "stat";
            stat.Size = new Size(23, 18);
            stat.SizeMode = PictureBoxSizeMode.Zoom;
            stat.TabIndex = 11;
            stat.TabStop = false;
            // 
            // scrol1
            // 
            scrol1.BackColor = Color.FromArgb(191, 115, 48);
            scrol1.Location = new Point(327, 0);
            scrol1.Name = "scrol1";
            scrol1.Size = new Size(3, 75);
            scrol1.TabIndex = 10;
            scrol1.Visible = false;
            // 
            // scrol
            // 
            scrol.BackColor = Color.FromArgb(191, 115, 48);
            scrol.Location = new Point(0, 0);
            scrol.Name = "scrol";
            scrol.Size = new Size(3, 75);
            scrol.TabIndex = 9;
            scrol.Visible = false;
            scrol.MouseEnter += Boxlivre_MouseEnter;
            scrol.MouseLeave += Boxlivre_MouseLeave;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = Properties.Resources.verified_social_media_logo_checkmark_badge_label_icon_197349;
            pictureBox2.Location = new Point(5, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(64, 75);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            pictureBox2.Click += Boxlivre_Click;
            pictureBox2.MouseEnter += Boxlivre_MouseEnter;
            pictureBox2.MouseLeave += Boxlivre_MouseLeave;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Gray;
            panel3.Location = new Point(72, 13);
            panel3.Name = "panel3";
            panel3.Size = new Size(1, 50);
            panel3.TabIndex = 8;
            panel3.Click += Boxlivre_Click;
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.BackColor = Color.Transparent;
            dateLabel.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateLabel.ForeColor = Color.Gray;
            dateLabel.Location = new Point(83, 52);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(68, 13);
            dateLabel.TabIndex = 7;
            dateLabel.Text = "14 Mai 2024";
            dateLabel.Click += Boxlivre_Click;
            dateLabel.MouseEnter += Boxlivre_MouseEnter;
            dateLabel.MouseLeave += Boxlivre_MouseLeave;
            // 
            // auteurLabel
            // 
            auteurLabel.AutoSize = true;
            auteurLabel.BackColor = Color.Transparent;
            auteurLabel.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            auteurLabel.ForeColor = Color.Gray;
            auteurLabel.Location = new Point(84, 35);
            auteurLabel.Name = "auteurLabel";
            auteurLabel.Size = new Size(121, 13);
            auteurLabel.TabIndex = 6;
            auteurLabel.Text = "Ratsimbazafy Emanuel";
            auteurLabel.Click += Boxlivre_Click;
            auteurLabel.MouseEnter += Boxlivre_MouseEnter;
            auteurLabel.MouseLeave += Boxlivre_MouseLeave;
            // 
            // photoLabel
            // 
            photoLabel.BackColor = Color.Transparent;
            photoLabel.Image = Properties.Resources.open_book_icon_1531851;
            photoLabel.Location = new Point(251, 5);
            photoLabel.Name = "photoLabel";
            photoLabel.Size = new Size(71, 66);
            photoLabel.SizeMode = PictureBoxSizeMode.Zoom;
            photoLabel.TabIndex = 4;
            photoLabel.TabStop = false;
            photoLabel.Click += Boxlivre_Click;
            photoLabel.MouseEnter += Boxlivre_MouseEnter;
            photoLabel.MouseLeave += Boxlivre_MouseLeave;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Transparent;
            panel2.Controls.Add(titreLabel);
            panel2.Location = new Point(75, 11);
            panel2.Name = "panel2";
            panel2.Size = new Size(174, 22);
            panel2.TabIndex = 3;
            panel2.Click += Boxlivre_Click;
            panel2.MouseEnter += Boxlivre_MouseEnter;
            panel2.MouseLeave += Boxlivre_MouseLeave;
            // 
            // titreLabel
            // 
            titreLabel.AutoSize = true;
            titreLabel.BackColor = Color.Transparent;
            titreLabel.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titreLabel.ForeColor = Color.Black;
            titreLabel.Location = new Point(8, 4);
            titreLabel.Name = "titreLabel";
            titreLabel.Size = new Size(140, 16);
            titreLabel.TabIndex = 1;
            titreLabel.Text = "le reflet de janguah";
            titreLabel.Click += Boxlivre_Click;
            titreLabel.MouseEnter += Boxlivre_MouseEnter;
            titreLabel.MouseLeave += Boxlivre_MouseLeave;
            // 
            // boxlivre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 250, 250);
            Controls.Add(panel1);
            Name = "boxlivre";
            Size = new Size(331, 75);
            Load += boxlivre_Load;
            Click += Boxlivre_Click;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)stat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)photoLabel).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        public Panel panel1;
        public Panel panel2;
        public Label titreLabel;
        public PictureBox photoLabel;
        public Label auteurLabel;
        public Label dateLabel;
        public PictureBox pictureBox2;
        public Panel panel3;
        public Panel scrol;
        
        Panel scrol1;
        public PictureBox stat;
    }
}
