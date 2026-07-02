namespace GestionBibliotheque.Adherent
{
    partial class parametre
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(parametre));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            quite = new Button();
            minimise_btn = new Button();
            label1 = new Label();
            parametre_timer = new System.Windows.Forms.Timer(components);
            label2 = new Label();
            dureE = new NumericUpDown();
            label3 = new Label();
            label4 = new Label();
            nbrexemple = new NumericUpDown();
            nbrArrmoire = new NumericUpDown();
            btn_applique = new Button();
            btn_reset = new Button();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dureE).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nbrexemple).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nbrArrmoire).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(250, 250, 250);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(quite);
            panel1.Controls.Add(minimise_btn);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(380, 32);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.reglages;
            pictureBox1.Location = new Point(9, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(26, 23);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // quite
            // 
            quite.Cursor = Cursors.Hand;
            quite.FlatAppearance.BorderSize = 0;
            quite.FlatAppearance.MouseDownBackColor = SystemColors.Control;
            quite.FlatAppearance.MouseOverBackColor = SystemColors.Control;
            quite.FlatStyle = FlatStyle.Flat;
            quite.Image = (Image)resources.GetObject("quite.Image");
            quite.Location = new Point(347, 3);
            quite.Name = "quite";
            quite.Size = new Size(24, 28);
            quite.TabIndex = 47;
            quite.UseVisualStyleBackColor = true;
            quite.Click += quite_Click;
            // 
            // minimise_btn
            // 
            minimise_btn.Cursor = Cursors.Hand;
            minimise_btn.FlatAppearance.BorderSize = 0;
            minimise_btn.FlatAppearance.MouseDownBackColor = SystemColors.Control;
            minimise_btn.FlatAppearance.MouseOverBackColor = SystemColors.Control;
            minimise_btn.FlatStyle = FlatStyle.Flat;
            minimise_btn.Image = (Image)resources.GetObject("minimise_btn.Image");
            minimise_btn.Location = new Point(319, 2);
            minimise_btn.Name = "minimise_btn";
            minimise_btn.Size = new Size(22, 28);
            minimise_btn.TabIndex = 48;
            minimise_btn.UseVisualStyleBackColor = true;
            minimise_btn.Click += minimise_btn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(43, 7);
            label1.Name = "label1";
            label1.Size = new Size(80, 16);
            label1.TabIndex = 0;
            label1.Text = "Parametres";
            // 
            // parametre_timer
            // 
            parametre_timer.Enabled = true;
            parametre_timer.Interval = 1;
            parametre_timer.Tick += parametre_timer_Tick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 8.25F, FontStyle.Italic);
            label2.ForeColor = SystemColors.ControlDarkDark;
            label2.ImageAlign = ContentAlignment.MiddleLeft;
            label2.Location = new Point(16, 76);
            label2.Name = "label2";
            label2.Size = new Size(236, 15);
            label2.TabIndex = 1;
            label2.Text = "Duré du jour pour un emprunt à domicile ";
            // 
            // dureE
            // 
            dureE.Location = new Point(278, 59);
            dureE.Name = "dureE";
            dureE.Size = new Size(84, 23);
            dureE.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 8.25F, FontStyle.Italic);
            label3.ForeColor = SystemColors.ControlDarkDark;
            label3.Location = new Point(19, 135);
            label3.Name = "label3";
            label3.Size = new Size(229, 15);
            label3.TabIndex = 3;
            label3.Text = "Nombre de copie pour le statut occupé";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 8.25F, FontStyle.Italic);
            label4.ForeColor = SystemColors.ControlDarkDark;
            label4.Location = new Point(20, 194);
            label4.Name = "label4";
            label4.Size = new Size(142, 15);
            label4.TabIndex = 4;
            label4.Text = "Nombre d'Armoire utilisé";
            // 
            // nbrexemple
            // 
            nbrexemple.Location = new Point(278, 116);
            nbrexemple.Name = "nbrexemple";
            nbrexemple.Size = new Size(84, 23);
            nbrexemple.TabIndex = 5;
            // 
            // nbrArrmoire
            // 
            nbrArrmoire.Location = new Point(278, 176);
            nbrArrmoire.Name = "nbrArrmoire";
            nbrArrmoire.Size = new Size(84, 23);
            nbrArrmoire.TabIndex = 6;
            // 
            // btn_applique
            // 
            btn_applique.FlatAppearance.MouseDownBackColor = Color.FromArgb(250, 250, 250);
            btn_applique.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 250, 250);
            btn_applique.Font = new Font("Century Gothic", 9F);
            btn_applique.Location = new Point(251, 241);
            btn_applique.Name = "btn_applique";
            btn_applique.Size = new Size(111, 32);
            btn_applique.TabIndex = 7;
            btn_applique.Text = "Appliquer";
            btn_applique.UseVisualStyleBackColor = true;
            btn_applique.Click += btn_applique_Click;
            // 
            // btn_reset
            // 
            btn_reset.FlatAppearance.MouseDownBackColor = Color.FromArgb(250, 250, 250);
            btn_reset.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 250, 250);
            btn_reset.Font = new Font("Century Gothic", 9F);
            btn_reset.Location = new Point(124, 241);
            btn_reset.Name = "btn_reset";
            btn_reset.Size = new Size(111, 32);
            btn_reset.TabIndex = 8;
            btn_reset.Text = "Annuler";
            btn_reset.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial Rounded MT Bold", 9.75F);
            label5.Location = new Point(16, 61);
            label5.Name = "label5";
            label5.Size = new Size(116, 15);
            label5.TabIndex = 9;
            label5.Text = "Duré d'emprunte";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial Rounded MT Bold", 9.75F);
            label6.Location = new Point(16, 118);
            label6.Name = "label6";
            label6.Size = new Size(134, 15);
            label6.TabIndex = 10;
            label6.Text = "Exemplaire Occupé";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial Rounded MT Bold", 9.75F);
            label7.Location = new Point(19, 178);
            label7.Name = "label7";
            label7.Size = new Size(126, 15);
            label7.TabIndex = 11;
            label7.Text = "Nombre d'Armoire";
            // 
            // parametre
            // 
            AutoScaleDimensions = new SizeF(8F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(380, 290);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(btn_reset);
            Controls.Add(btn_applique);
            Controls.Add(nbrArrmoire);
            Controls.Add(nbrexemple);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(dureE);
            Controls.Add(label2);
            Controls.Add(panel1);
            Font = new Font("Arial Rounded MT Bold", 9.75F);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "parametre";
            Opacity = 0D;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "parametre";
            Load += parametre_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dureE).EndInit();
            ((System.ComponentModel.ISupportInitialize)nbrexemple).EndInit();
            ((System.ComponentModel.ISupportInitialize)nbrArrmoire).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button quite;
        private Button minimise_btn;
        private PictureBox pictureBox1;
        private System.Windows.Forms.Timer parametre_timer;
        private Label label2;
        private NumericUpDown dureE;
        private Label label3;
        private Label label4;
        private NumericUpDown nbrexemple;
        private NumericUpDown nbrArrmoire;
        private Button btn_applique;
        private Button btn_reset;
        private Label label5;
        private Label label6;
        private Label label7;
    }
}