namespace GestionBibliotheque.Emprunte
{
    partial class RetourLivre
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
            btn_rendre = new Button();
            label1 = new Label();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            NumRecupere = new TextBox();
            border1 = new GestionBibliotheque.composant.border();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // btn_rendre
            // 
            btn_rendre.BackColor = Color.FromArgb(191, 115, 48);
            btn_rendre.FlatAppearance.BorderSize = 0;
            btn_rendre.FlatAppearance.MouseDownBackColor = Color.FromArgb(161, 97, 40);
            btn_rendre.FlatAppearance.MouseOverBackColor = Color.FromArgb(161, 97, 40);
            btn_rendre.FlatStyle = FlatStyle.Flat;
            btn_rendre.Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_rendre.ForeColor = Color.White;
            btn_rendre.Location = new Point(444, 306);
            btn_rendre.Name = "btn_rendre";
            btn_rendre.Size = new Size(358, 38);
            btn_rendre.TabIndex = 129;
            btn_rendre.Text = "Rendre";
            btn_rendre.UseVisualStyleBackColor = false;
            btn_rendre.Click += btn_reserver_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(250, 250, 250);
            label1.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(376, 30);
            label1.Name = "label1";
            label1.Size = new Size(128, 28);
            label1.TabIndex = 131;
            label1.Text = "Restitution";
            // 
            // pictureBox3
            // 
            pictureBox3.BackgroundImage = Properties.Resources.a_cpng;
            pictureBox3.Location = new Point(24, 21);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(84, 63);
            pictureBox3.TabIndex = 132;
            pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.a_cpng;
            pictureBox1.Location = new Point(751, 21);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(84, 63);
            pictureBox1.TabIndex = 133;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.istockphoto_1278721683_612x612;
            pictureBox2.Location = new Point(24, 127);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(372, 247);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 137;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(420, 169);
            label2.Name = "label2";
            label2.Size = new Size(419, 19);
            label2.TabIndex = 138;
            label2.Text = "Veuillez saisir votre numero de Récuperation de Livre";
            // 
            // NumRecupere
            // 
            NumRecupere.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            NumRecupere.Location = new Point(484, 208);
            NumRecupere.Margin = new Padding(8);
            NumRecupere.Name = "NumRecupere";
            NumRecupere.PlaceholderText = "M0000-L0000";
            NumRecupere.Size = new Size(284, 33);
            NumRecupere.TabIndex = 139;
            NumRecupere.TextAlign = HorizontalAlignment.Center;
            NumRecupere.TextChanged += NumRecupere_TextChanged;
            NumRecupere.KeyPress += NumRecupere_KeyPress;
            // 
            // border1
            // 
            border1.BackColor = Color.FromArgb(250, 250, 250);
            border1.Location = new Point(326, 21);
            border1.Name = "border1";
            border1.Size = new Size(233, 46);
            border1.TabIndex = 140;
            // 
            // RetourLivre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(label1);
            Controls.Add(border1);
            Controls.Add(NumRecupere);
            Controls.Add(label2);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(pictureBox3);
            Controls.Add(btn_rendre);
            Name = "RetourLivre";
            Size = new Size(862, 466);
            Load += RetourLivre_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btn_rendre;
        private Label label1;
        private PictureBox pictureBox3;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label label2;
        private TextBox NumRecupere;
        private composant.border border1;
    }
}
