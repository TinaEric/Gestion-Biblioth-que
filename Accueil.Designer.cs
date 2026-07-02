namespace GestionBibliotheque
{
    partial class Accueil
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Accueil));
            panel1 = new Panel();
            btn_livreRetour = new Button();
            scrolbar = new Panel();
            btn_ouvrage = new Button();
            btn_deconnecter = new Button();
            btn_accueil = new Button();
            date = new Label();
            panel2 = new Panel();
            panel3 = new Panel();
            panel4 = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            ora = new Label();
            panel7 = new Panel();
            button2 = new Button();
            actualise = new Button();
            Encours = new Label();
            label2 = new Label();
            pret = new Label();
            label5 = new Label();
            dispo = new Label();
            label7 = new Label();
            droite = new Button();
            gauche = new Button();
            livrePage1 = new GestionBibliotheque.composant.LivrePage();
            retourLivre1 = new GestionBibliotheque.Emprunte.RetourLivre();
            pretDomicile1 = new GestionBibliotheque.Adherent.PretDomicile();
            pretSurPlace1 = new GestionBibliotheque.Adherent.PretSurPlace();
            border1 = new GestionBibliotheque.composant.border();
            border2 = new GestionBibliotheque.composant.border();
            border3 = new GestionBibliotheque.composant.border();
            voir = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(40, 39, 40);
            panel1.Controls.Add(btn_livreRetour);
            panel1.Controls.Add(scrolbar);
            panel1.Controls.Add(btn_ouvrage);
            panel1.Controls.Add(btn_deconnecter);
            panel1.Controls.Add(btn_accueil);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(178, 580);
            panel1.TabIndex = 0;
            // 
            // btn_livreRetour
            // 
            btn_livreRetour.FlatAppearance.BorderSize = 0;
            btn_livreRetour.FlatStyle = FlatStyle.Flat;
            btn_livreRetour.Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_livreRetour.ForeColor = Color.White;
            btn_livreRetour.Image = (Image)resources.GetObject("btn_livreRetour.Image");
            btn_livreRetour.ImageAlign = ContentAlignment.MiddleLeft;
            btn_livreRetour.Location = new Point(10, 176);
            btn_livreRetour.Name = "btn_livreRetour";
            btn_livreRetour.Size = new Size(162, 30);
            btn_livreRetour.TabIndex = 8;
            btn_livreRetour.Text = " Livre Retour";
            btn_livreRetour.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn_livreRetour.UseVisualStyleBackColor = true;
            btn_livreRetour.Click += btn_livreRetour_Click;
            // 
            // scrolbar
            // 
            scrolbar.BackColor = Color.FromArgb(191, 115, 48);
            scrolbar.Location = new Point(1, 129);
            scrolbar.Name = "scrolbar";
            scrolbar.Size = new Size(5, 40);
            scrolbar.TabIndex = 3;
            // 
            // btn_ouvrage
            // 
            btn_ouvrage.FlatAppearance.BorderSize = 0;
            btn_ouvrage.FlatStyle = FlatStyle.Flat;
            btn_ouvrage.Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_ouvrage.ForeColor = Color.White;
            btn_ouvrage.Image = (Image)resources.GetObject("btn_ouvrage.Image");
            btn_ouvrage.ImageAlign = ContentAlignment.MiddleLeft;
            btn_ouvrage.Location = new Point(10, 218);
            btn_ouvrage.Name = "btn_ouvrage";
            btn_ouvrage.Size = new Size(162, 30);
            btn_ouvrage.TabIndex = 6;
            btn_ouvrage.Text = " Ouvrage";
            btn_ouvrage.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn_ouvrage.UseVisualStyleBackColor = true;
            btn_ouvrage.Click += btn_ouvrage_Click;
            // 
            // btn_deconnecter
            // 
            btn_deconnecter.FlatAppearance.BorderSize = 0;
            btn_deconnecter.FlatStyle = FlatStyle.Flat;
            btn_deconnecter.Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_deconnecter.ForeColor = Color.White;
            btn_deconnecter.Image = (Image)resources.GetObject("btn_deconnecter.Image");
            btn_deconnecter.ImageAlign = ContentAlignment.MiddleLeft;
            btn_deconnecter.Location = new Point(10, 260);
            btn_deconnecter.Name = "btn_deconnecter";
            btn_deconnecter.Size = new Size(162, 30);
            btn_deconnecter.TabIndex = 5;
            btn_deconnecter.Text = " Deconnecter";
            btn_deconnecter.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn_deconnecter.UseVisualStyleBackColor = true;
            btn_deconnecter.Click += btn_deconnecter_Click;
            // 
            // btn_accueil
            // 
            btn_accueil.FlatAppearance.BorderSize = 0;
            btn_accueil.FlatStyle = FlatStyle.Flat;
            btn_accueil.Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_accueil.ForeColor = Color.White;
            btn_accueil.Image = (Image)resources.GetObject("btn_accueil.Image");
            btn_accueil.ImageAlign = ContentAlignment.MiddleLeft;
            btn_accueil.Location = new Point(10, 133);
            btn_accueil.Name = "btn_accueil";
            btn_accueil.Size = new Size(162, 30);
            btn_accueil.TabIndex = 4;
            btn_accueil.Text = "  Accueil";
            btn_accueil.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn_accueil.UseVisualStyleBackColor = true;
            btn_accueil.Click += btn_accueil_Click;
            // 
            // date
            // 
            date.AutoSize = true;
            date.Font = new Font("Bahnschrift", 9.75F);
            date.ForeColor = Color.Black;
            date.Location = new Point(383, 23);
            date.Name = "date";
            date.Size = new Size(36, 16);
            date.TabIndex = 8;
            date.Text = "label";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(191, 115, 48);
            panel2.Controls.Add(panel3);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(178, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(862, 10);
            panel2.TabIndex = 1;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Firebrick;
            panel3.Location = new Point(75, 12);
            panel3.Name = "panel3";
            panel3.Size = new Size(107, 128);
            panel3.TabIndex = 2;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(191, 115, 48);
            panel4.Controls.Add(pictureBox1);
            panel4.Controls.Add(label1);
            panel4.Location = new Point(222, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(79, 108);
            panel4.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.open_book_icon_153185;
            pictureBox1.Location = new Point(-1, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(80, 62);
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(8, 72);
            label1.Name = "label1";
            label1.Size = new Size(58, 18);
            label1.TabIndex = 3;
            label1.Text = "Library";
            // 
            // button5
            // 
            button5.Cursor = Cursors.Hand;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatAppearance.MouseDownBackColor = Color.Silver;
            button5.FlatAppearance.MouseOverBackColor = Color.Silver;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Image = (Image)resources.GetObject("button5.Image");
            button5.Location = new Point(1008, 12);
            button5.Name = "button5";
            button5.Size = new Size(30, 23);
            button5.TabIndex = 8;
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Cursor = Cursors.Hand;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatAppearance.MouseDownBackColor = Color.Silver;
            button6.FlatAppearance.MouseOverBackColor = Color.Silver;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Image = (Image)resources.GetObject("button6.Image");
            button6.Location = new Point(614, 23);
            button6.Name = "button6";
            button6.Size = new Size(30, 23);
            button6.TabIndex = 11;
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.Cursor = Cursors.Hand;
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatAppearance.MouseDownBackColor = Color.Silver;
            button7.FlatAppearance.MouseOverBackColor = Color.Silver;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Image = (Image)resources.GetObject("button7.Image");
            button7.Location = new Point(578, 23);
            button7.Name = "button7";
            button7.Size = new Size(30, 23);
            button7.TabIndex = 10;
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button8
            // 
            button8.Cursor = Cursors.Hand;
            button8.FlatAppearance.BorderSize = 0;
            button8.FlatAppearance.MouseDownBackColor = Color.Silver;
            button8.FlatAppearance.MouseOverBackColor = Color.Silver;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Image = (Image)resources.GetObject("button8.Image");
            button8.Location = new Point(542, 23);
            button8.Name = "button8";
            button8.Size = new Size(30, 23);
            button8.TabIndex = 9;
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            // 
            // ora
            // 
            ora.AutoSize = true;
            ora.Font = new Font("Bahnschrift", 9.75F);
            ora.Location = new Point(383, 42);
            ora.Name = "ora";
            ora.Size = new Size(43, 16);
            ora.TabIndex = 13;
            ora.Text = "label2";
            // 
            // panel7
            // 
            panel7.BackColor = SystemColors.AppWorkspace;
            panel7.Location = new Point(376, 23);
            panel7.Name = "panel7";
            panel7.Size = new Size(1, 35);
            panel7.TabIndex = 14;
            // 
            // button2
            // 
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseDownBackColor = Color.Silver;
            button2.FlatAppearance.MouseOverBackColor = Color.Silver;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Image = (Image)resources.GetObject("button2.Image");
            button2.Location = new Point(985, 12);
            button2.Name = "button2";
            button2.Size = new Size(21, 23);
            button2.TabIndex = 20;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // actualise
            // 
            actualise.Cursor = Cursors.Hand;
            actualise.FlatAppearance.BorderSize = 0;
            actualise.FlatAppearance.MouseDownBackColor = Color.Silver;
            actualise.FlatAppearance.MouseOverBackColor = Color.Silver;
            actualise.FlatStyle = FlatStyle.Flat;
            actualise.Image = (Image)resources.GetObject("actualise.Image");
            actualise.Location = new Point(650, 23);
            actualise.Name = "actualise";
            actualise.Size = new Size(30, 23);
            actualise.TabIndex = 24;
            actualise.UseVisualStyleBackColor = true;
            actualise.Click += actualise_Click;
            // 
            // Encours
            // 
            Encours.AutoSize = true;
            Encours.BackColor = Color.FromArgb(250, 250, 250);
            Encours.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Encours.ForeColor = Color.FromArgb(191, 115, 48);
            Encours.Location = new Point(850, 81);
            Encours.Name = "Encours";
            Encours.Size = new Size(16, 18);
            Encours.TabIndex = 1;
            Encours.Text = "5";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(250, 250, 250);
            label2.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(191, 115, 48);
            label2.Location = new Point(770, 81);
            label2.Name = "label2";
            label2.Size = new Size(77, 18);
            label2.TabIndex = 0;
            label2.Text = "En cours :";
            // 
            // pret
            // 
            pret.AutoSize = true;
            pret.BackColor = Color.FromArgb(250, 250, 250);
            pret.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            pret.ForeColor = Color.FromArgb(191, 115, 48);
            pret.Location = new Point(699, 81);
            pret.Name = "pret";
            pret.Size = new Size(16, 18);
            pret.TabIndex = 1;
            pret.Text = "5";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.FromArgb(250, 250, 250);
            label5.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(191, 115, 48);
            label5.Location = new Point(654, 81);
            label5.Name = "label5";
            label5.Size = new Size(43, 18);
            label5.TabIndex = 0;
            label5.Text = "Prêt :";
            // 
            // dispo
            // 
            dispo.AutoSize = true;
            dispo.BackColor = Color.FromArgb(250, 250, 250);
            dispo.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dispo.ForeColor = Color.FromArgb(191, 115, 48);
            dispo.Location = new Point(977, 81);
            dispo.Name = "dispo";
            dispo.Size = new Size(16, 18);
            dispo.TabIndex = 1;
            dispo.Text = "5";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.FromArgb(250, 250, 250);
            label7.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(191, 115, 48);
            label7.Location = new Point(911, 81);
            label7.Name = "label7";
            label7.Size = new Size(64, 18);
            label7.TabIndex = 0;
            label7.Text = "Retard :";
            // 
            // droite
            // 
            droite.FlatAppearance.BorderColor = Color.FromArgb(191, 115, 48);
            droite.FlatAppearance.BorderSize = 2;
            droite.FlatStyle = FlatStyle.Flat;
            droite.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            droite.Image = (Image)resources.GetObject("droite.Image");
            droite.ImageAlign = ContentAlignment.MiddleRight;
            droite.Location = new Point(861, 546);
            droite.Name = "droite";
            droite.Size = new Size(151, 27);
            droite.TabIndex = 30;
            droite.Text = "Prêt à Domicile";
            droite.UseVisualStyleBackColor = true;
            droite.Click += button1_Click;
            // 
            // gauche
            // 
            gauche.FlatAppearance.BorderColor = Color.FromArgb(191, 115, 48);
            gauche.FlatAppearance.BorderSize = 2;
            gauche.FlatStyle = FlatStyle.Flat;
            gauche.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gauche.Image = (Image)resources.GetObject("gauche.Image");
            gauche.ImageAlign = ContentAlignment.MiddleLeft;
            gauche.Location = new Point(207, 546);
            gauche.Name = "gauche";
            gauche.Size = new Size(165, 27);
            gauche.TabIndex = 35;
            gauche.Text = "Lecture sur Place";
            gauche.UseVisualStyleBackColor = true;
            gauche.Click += button3_Click;
            // 
            // livrePage1
            // 
            livrePage1.Location = new Point(178, 114);
            livrePage1.Name = "livrePage1";
            livrePage1.Size = new Size(862, 466);
            livrePage1.TabIndex = 36;
            // 
            // retourLivre1
            // 
            retourLivre1.BackColor = SystemColors.Control;
            retourLivre1.Location = new Point(178, 114);
            retourLivre1.Name = "retourLivre1";
            retourLivre1.Size = new Size(862, 466);
            retourLivre1.TabIndex = 37;
            // 
            // pretDomicile1
            // 
            pretDomicile1.Location = new Point(178, 114);
            pretDomicile1.Name = "pretDomicile1";
            pretDomicile1.Size = new Size(862, 466);
            pretDomicile1.TabIndex = 38;
            // 
            // pretSurPlace1
            // 
            pretSurPlace1.Location = new Point(178, 114);
            pretSurPlace1.Name = "pretSurPlace1";
            pretSurPlace1.Size = new Size(862, 466);
            pretSurPlace1.TabIndex = 39;
            // 
            // border1
            // 
            border1.BackColor = Color.FromArgb(250, 250, 250);
            border1.Location = new Point(646, 77);
            border1.Name = "border1";
            border1.Size = new Size(87, 29);
            border1.TabIndex = 40;
            // 
            // border2
            // 
            border2.BackColor = Color.FromArgb(250, 250, 250);
            border2.Location = new Point(759, 76);
            border2.Name = "border2";
            border2.Size = new Size(122, 29);
            border2.TabIndex = 43;
            // 
            // border3
            // 
            border3.BackColor = Color.FromArgb(250, 250, 250);
            border3.Location = new Point(904, 76);
            border3.Name = "border3";
            border3.Size = new Size(103, 29);
            border3.TabIndex = 46;
            // 
            // voir
            // 
            voir.FlatAppearance.BorderSize = 0;
            voir.FlatStyle = FlatStyle.Flat;
            voir.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            voir.Image = Properties.Resources.star1;
            voir.ImageAlign = ContentAlignment.MiddleLeft;
            voir.Location = new Point(510, 513);
            voir.Name = "voir";
            voir.Size = new Size(205, 32);
            voir.TabIndex = 131;
            voir.Text = "Voir les Membre en retard";
            voir.TextImageRelation = TextImageRelation.ImageBeforeText;
            voir.UseVisualStyleBackColor = true;
            voir.Click += voir_Click;
            // 
            // Accueil
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1040, 580);
            Controls.Add(voir);
            Controls.Add(dispo);
            Controls.Add(Encours);
            Controls.Add(label7);
            Controls.Add(label2);
            Controls.Add(border3);
            Controls.Add(border2);
            Controls.Add(pret);
            Controls.Add(label5);
            Controls.Add(border1);
            Controls.Add(droite);
            Controls.Add(gauche);
            Controls.Add(pretSurPlace1);
            Controls.Add(pretDomicile1);
            Controls.Add(retourLivre1);
            Controls.Add(livrePage1);
            Controls.Add(actualise);
            Controls.Add(button2);
            Controls.Add(panel7);
            Controls.Add(ora);
            Controls.Add(date);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button7);
            Controls.Add(button8);
            Controls.Add(panel4);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Accueil";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Accueil";
            Load += Accueil_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Label label1;
        private Button btn_ouvrage;
        private Button btn_deconnecter;
        private Button btn_accueil;
        private Panel scrolbar;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private PictureBox pictureBox1;
        private Label date;
        private System.Windows.Forms.Timer timer1;
        private Label ora;
        private Panel panel7;
        private ouvrage ouvrage1;
        private Button button2;
        private Button btn_livreRetour;
        private Button actualise;
        private Label label2;
        private Label Encours;
        private Label pret;
        private Label label5;
        private Label dispo;
        private Label label7;
        private Button droite;
        private Button gauche;
        private composant.LivrePage livrePage1;
        private Emprunte.RetourLivre retourLivre1;
        private Adherent.PretDomicile pretDomicile1;
        private Adherent.PretSurPlace pretSurPlace1;
        private composant.border border1;
        private composant.border border2;
        private composant.border border3;
        private Button voir;
    }
}