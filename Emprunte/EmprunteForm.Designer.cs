namespace GestionBibliotheque.Emprunte
{
    partial class EmprunteForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmprunteForm));
            nomAdherent = new TextBox();
            typeInteraction = new ComboBox();
            nomA = new Label();
            inter = new Label();
            label5 = new Label();
            label6 = new Label();
            label18 = new Label();
            label1 = new Label();
            btn_valide = new Button();
            BtnAnnuler = new Button();
            button2 = new Button();
            button5 = new Button();
            image_affiche = new PictureBox();
            titre_affiche = new Label();
            auteur_affiche = new Label();
            adre = new Label();
            adresse_adherent = new TextBox();
            acti = new Label();
            email = new Label();
            email_adherent = new TextBox();
            dateP = new Label();
            dateDebut = new TextBox();
            dateRetour = new TextBox();
            heureDebut = new TextBox();
            metier_adherent = new TextBox();
            border1 = new GestionBibliotheque.composant.border();
            ID_Emprunte = new Label();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            panel2 = new Panel();
            textBox1 = new TextBox();
            membre_timer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)image_affiche).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // nomAdherent
            // 
            nomAdherent.BackColor = Color.White;
            nomAdherent.Cursor = Cursors.IBeam;
            nomAdherent.ForeColor = Color.Black;
            nomAdherent.Location = new Point(142, 132);
            nomAdherent.Margin = new Padding(4);
            nomAdherent.Name = "nomAdherent";
            nomAdherent.Size = new Size(223, 24);
            nomAdherent.TabIndex = 2;
            // 
            // typeInteraction
            // 
            typeInteraction.BackColor = SystemColors.Control;
            typeInteraction.Cursor = Cursors.Hand;
            typeInteraction.DropDownStyle = ComboBoxStyle.DropDownList;
            typeInteraction.FormattingEnabled = true;
            typeInteraction.Location = new Point(187, 76);
            typeInteraction.Margin = new Padding(4);
            typeInteraction.Name = "typeInteraction";
            typeInteraction.Size = new Size(165, 26);
            typeInteraction.TabIndex = 4;
            typeInteraction.SelectedIndexChanged += typeInteraction_SelectedIndexChanged;
            // 
            // nomA
            // 
            nomA.AutoSize = true;
            nomA.Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nomA.ForeColor = Color.Black;
            nomA.Location = new Point(41, 132);
            nomA.Margin = new Padding(4, 0, 4, 0);
            nomA.Name = "nomA";
            nomA.Size = new Size(47, 20);
            nomA.TabIndex = 7;
            nomA.Text = "Nom ";
            // 
            // inter
            // 
            inter.AutoSize = true;
            inter.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            inter.ForeColor = Color.Black;
            inter.Location = new Point(68, 79);
            inter.Margin = new Padding(4, 0, 4, 0);
            inter.Name = "inter";
            inter.Size = new Size(107, 18);
            inter.TabIndex = 9;
            inter.Text = "INTERACTION ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 9F, FontStyle.Italic);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(148, 329);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(80, 16);
            label5.TabIndex = 10;
            label5.Text = "DateDebut :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 9F, FontStyle.Italic);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(148, 361);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(82, 16);
            label6.TabIndex = 11;
            label6.Text = "DateRetour :";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Century Gothic", 9F, FontStyle.Italic);
            label18.ForeColor = Color.Black;
            label18.Location = new Point(148, 390);
            label18.Margin = new Padding(4, 0, 4, 0);
            label18.Name = "label18";
            label18.Size = new Size(106, 16);
            label18.TabIndex = 120;
            label18.Text = "Heure de debut :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(314, 5);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(177, 23);
            label1.TabIndex = 124;
            label1.Text = "Nouveau Membre";
            // 
            // btn_valide
            // 
            btn_valide.BackColor = Color.White;
            btn_valide.Cursor = Cursors.Hand;
            btn_valide.FlatAppearance.BorderColor = Color.FromArgb(191, 115, 48);
            btn_valide.FlatAppearance.BorderSize = 2;
            btn_valide.FlatStyle = FlatStyle.Flat;
            btn_valide.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_valide.ForeColor = Color.FromArgb(191, 115, 48);
            btn_valide.Location = new Point(594, 372);
            btn_valide.Margin = new Padding(4);
            btn_valide.Name = "btn_valide";
            btn_valide.Size = new Size(147, 34);
            btn_valide.TabIndex = 126;
            btn_valide.Text = "Valider";
            btn_valide.UseVisualStyleBackColor = false;
            btn_valide.Click += btn_valide_Click;
            btn_valide.MouseEnter += btn_valide_MouseEnter;
            btn_valide.MouseLeave += btn_valide_MouseLeave;
            // 
            // BtnAnnuler
            // 
            BtnAnnuler.BackColor = Color.White;
            BtnAnnuler.Cursor = Cursors.Hand;
            BtnAnnuler.FlatAppearance.BorderColor = Color.FromArgb(191, 115, 48);
            BtnAnnuler.FlatAppearance.BorderSize = 2;
            BtnAnnuler.FlatStyle = FlatStyle.Flat;
            BtnAnnuler.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnAnnuler.ForeColor = Color.FromArgb(191, 115, 48);
            BtnAnnuler.Location = new Point(409, 372);
            BtnAnnuler.Margin = new Padding(4);
            BtnAnnuler.Name = "BtnAnnuler";
            BtnAnnuler.Size = new Size(147, 34);
            BtnAnnuler.TabIndex = 125;
            BtnAnnuler.Text = "Annuler";
            BtnAnnuler.UseVisualStyleBackColor = false;
            BtnAnnuler.Click += BtnAnnuler_Click;
            BtnAnnuler.MouseEnter += BtnAnnuler_MouseEnter;
            BtnAnnuler.MouseLeave += BtnAnnuler_MouseLeave;
            // 
            // button2
            // 
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseDownBackColor = Color.Silver;
            button2.FlatAppearance.MouseOverBackColor = Color.Silver;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Image = (Image)resources.GetObject("button2.Image");
            button2.Location = new Point(717, 2);
            button2.Margin = new Padding(4);
            button2.Name = "button2";
            button2.Size = new Size(24, 28);
            button2.TabIndex = 128;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button5
            // 
            button5.Cursor = Cursors.Hand;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatAppearance.MouseDownBackColor = Color.Silver;
            button5.FlatAppearance.MouseOverBackColor = Color.Silver;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Image = (Image)resources.GetObject("button5.Image");
            button5.Location = new Point(746, 2);
            button5.Margin = new Padding(4);
            button5.Name = "button5";
            button5.Size = new Size(36, 28);
            button5.TabIndex = 127;
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // image_affiche
            // 
            image_affiche.Location = new Point(485, 150);
            image_affiche.Margin = new Padding(4);
            image_affiche.Name = "image_affiche";
            image_affiche.Size = new Size(149, 117);
            image_affiche.SizeMode = PictureBoxSizeMode.Zoom;
            image_affiche.TabIndex = 129;
            image_affiche.TabStop = false;
            // 
            // titre_affiche
            // 
            titre_affiche.AutoSize = true;
            titre_affiche.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titre_affiche.ForeColor = Color.Black;
            titre_affiche.Location = new Point(498, 276);
            titre_affiche.Margin = new Padding(4, 0, 4, 0);
            titre_affiche.Name = "titre_affiche";
            titre_affiche.Size = new Size(49, 25);
            titre_affiche.TabIndex = 131;
            titre_affiche.Text = "titre";
            titre_affiche.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // auteur_affiche
            // 
            auteur_affiche.AutoSize = true;
            auteur_affiche.BackColor = Color.Transparent;
            auteur_affiche.Font = new Font("Century Gothic", 8.25F);
            auteur_affiche.ForeColor = Color.Gray;
            auteur_affiche.Location = new Point(498, 307);
            auteur_affiche.Margin = new Padding(4, 0, 4, 0);
            auteur_affiche.Name = "auteur_affiche";
            auteur_affiche.Size = new Size(42, 16);
            auteur_affiche.TabIndex = 132;
            auteur_affiche.Text = "Auteur";
            // 
            // adre
            // 
            adre.AutoSize = true;
            adre.Font = new Font("Century Gothic", 11.25F);
            adre.ForeColor = Color.Black;
            adre.Location = new Point(41, 263);
            adre.Margin = new Padding(4, 0, 4, 0);
            adre.Name = "adre";
            adre.Size = new Size(71, 20);
            adre.TabIndex = 141;
            adre.Text = "Adresse ";
            // 
            // adresse_adherent
            // 
            adresse_adherent.BackColor = Color.White;
            adresse_adherent.Cursor = Cursors.IBeam;
            adresse_adherent.Font = new Font("Century Gothic", 9.75F);
            adresse_adherent.ForeColor = Color.Black;
            adresse_adherent.Location = new Point(142, 263);
            adresse_adherent.Margin = new Padding(4);
            adresse_adherent.Name = "adresse_adherent";
            adresse_adherent.Size = new Size(223, 23);
            adresse_adherent.TabIndex = 140;
            // 
            // acti
            // 
            acti.AutoSize = true;
            acti.Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            acti.ForeColor = Color.Black;
            acti.Location = new Point(41, 220);
            acti.Margin = new Padding(4, 0, 4, 0);
            acti.Name = "acti";
            acti.Size = new Size(61, 20);
            acti.TabIndex = 139;
            acti.Text = "Métier ";
            // 
            // email
            // 
            email.AutoSize = true;
            email.Font = new Font("Century Gothic", 11.25F);
            email.ForeColor = Color.Black;
            email.Location = new Point(41, 176);
            email.Margin = new Padding(4, 0, 4, 0);
            email.Name = "email";
            email.Size = new Size(50, 20);
            email.TabIndex = 137;
            email.Text = "Email ";
            // 
            // email_adherent
            // 
            email_adherent.BackColor = Color.White;
            email_adherent.Cursor = Cursors.IBeam;
            email_adherent.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            email_adherent.ForeColor = Color.Black;
            email_adherent.Location = new Point(142, 176);
            email_adherent.Margin = new Padding(4);
            email_adherent.Name = "email_adherent";
            email_adherent.Size = new Size(223, 23);
            email_adherent.TabIndex = 136;
            // 
            // dateP
            // 
            dateP.AutoSize = true;
            dateP.BackColor = Color.Transparent;
            dateP.Font = new Font("Century Gothic", 8.25F);
            dateP.ForeColor = Color.Gray;
            dateP.Location = new Point(498, 323);
            dateP.Margin = new Padding(4, 0, 4, 0);
            dateP.Name = "dateP";
            dateP.Size = new Size(41, 16);
            dateP.TabIndex = 150;
            dateP.Text = "dateP";
            dateP.Click += dateP_Click;
            // 
            // dateDebut
            // 
            dateDebut.BackColor = Color.White;
            dateDebut.Cursor = Cursors.No;
            dateDebut.Font = new Font("Century Gothic", 9F);
            dateDebut.ForeColor = Color.Black;
            dateDebut.Location = new Point(241, 323);
            dateDebut.Name = "dateDebut";
            dateDebut.ReadOnly = true;
            dateDebut.Size = new Size(124, 22);
            dateDebut.TabIndex = 151;
            // 
            // dateRetour
            // 
            dateRetour.BackColor = Color.White;
            dateRetour.Cursor = Cursors.No;
            dateRetour.Font = new Font("Century Gothic", 9F);
            dateRetour.ForeColor = Color.Black;
            dateRetour.Location = new Point(241, 355);
            dateRetour.Name = "dateRetour";
            dateRetour.ReadOnly = true;
            dateRetour.Size = new Size(124, 22);
            dateRetour.TabIndex = 152;
            // 
            // heureDebut
            // 
            heureDebut.BackColor = Color.White;
            heureDebut.Cursor = Cursors.No;
            heureDebut.Font = new Font("Century Gothic", 9F);
            heureDebut.ForeColor = Color.Black;
            heureDebut.Location = new Point(278, 384);
            heureDebut.Name = "heureDebut";
            heureDebut.ReadOnly = true;
            heureDebut.Size = new Size(87, 22);
            heureDebut.TabIndex = 153;
            // 
            // metier_adherent
            // 
            metier_adherent.BackColor = Color.White;
            metier_adherent.Cursor = Cursors.IBeam;
            metier_adherent.ForeColor = Color.Black;
            metier_adherent.Location = new Point(142, 220);
            metier_adherent.Name = "metier_adherent";
            metier_adherent.Size = new Size(223, 24);
            metier_adherent.TabIndex = 155;
            metier_adherent.TextChanged += textBox1_TextChanged;
            // 
            // border1
            // 
            border1.BackColor = Color.FromArgb(191, 115, 48);
            border1.Location = new Point(446, 101);
            border1.Name = "border1";
            border1.Size = new Size(246, 39);
            border1.TabIndex = 156;
            // 
            // ID_Emprunte
            // 
            ID_Emprunte.AutoSize = true;
            ID_Emprunte.BackColor = Color.FromArgb(191, 115, 48);
            ID_Emprunte.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ID_Emprunte.ForeColor = Color.White;
            ID_Emprunte.Location = new Point(512, 109);
            ID_Emprunte.Name = "ID_Emprunte";
            ID_Emprunte.Size = new Size(109, 19);
            ID_Emprunte.TabIndex = 157;
            ID_Emprunte.Text = "M0010-L0010";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(191, 115, 48);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(button5);
            panel1.Controls.Add(button2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(784, 34);
            panel1.TabIndex = 158;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.open_book_icon_1531852;
            pictureBox1.Location = new Point(12, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(42, 34);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 159;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.vecteezy_teacher_desk_png_clipart_with_transparent_background_for_10331355;
            pictureBox2.Location = new Point(12, 323);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(130, 86);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 159;
            pictureBox2.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkGray;
            panel2.Location = new Point(490, 279);
            panel2.Name = "panel2";
            panel2.Size = new Size(1, 61);
            panel2.TabIndex = 160;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Century Gothic", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            textBox1.ForeColor = Color.Black;
            textBox1.Location = new Point(409, 51);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(332, 33);
            textBox1.TabIndex = 161;
            textBox1.Text = "Garder bien le Numero de récuperation suivant pour facilité la restitution du livre";
            textBox1.TextAlign = HorizontalAlignment.Center;
            // 
            // membre_timer
            // 
            membre_timer.Enabled = true;
            membre_timer.Interval = 1;
            membre_timer.Tick += membre_timer_Tick;
            // 
            // EmprunteForm
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(784, 442);
            Controls.Add(textBox1);
            Controls.Add(panel2);
            Controls.Add(pictureBox2);
            Controls.Add(panel1);
            Controls.Add(ID_Emprunte);
            Controls.Add(border1);
            Controls.Add(metier_adherent);
            Controls.Add(heureDebut);
            Controls.Add(dateRetour);
            Controls.Add(dateDebut);
            Controls.Add(dateP);
            Controls.Add(adre);
            Controls.Add(adresse_adherent);
            Controls.Add(acti);
            Controls.Add(email);
            Controls.Add(email_adherent);
            Controls.Add(auteur_affiche);
            Controls.Add(titre_affiche);
            Controls.Add(image_affiche);
            Controls.Add(btn_valide);
            Controls.Add(BtnAnnuler);
            Controls.Add(label18);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(inter);
            Controls.Add(nomA);
            Controls.Add(typeInteraction);
            Controls.Add(nomAdherent);
            Font = new Font("Microsoft Sans Serif", 11.25F);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "EmprunteForm";
            Opacity = 0D;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EmprunteForm";
            Load += EmprunteForm_Load;
            ((System.ComponentModel.ISupportInitialize)image_affiche).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox nomAdherent;
        private ComboBox typeInteraction;
        private Label nomA;
        private Label inter;
        private Label label5;
        private Label label6;
        private Label label18;
        private Label label1;
        private Button btn_valide;
        private Button BtnAnnuler;
        private Button button2;
        private Button button5;
        private PictureBox image_affiche;
        private Label titre_affiche;
        private Label auteur_affiche;
        private Label adre;
        public TextBox adresse_adherent;
        private Label acti;
        private Label email;
        public TextBox email_adherent;
        private Label dateP;
        private TextBox dateDebut;
        private TextBox dateRetour;
        private TextBox heureDebut;
        private TextBox metier_adherent;
        private composant.border border1;
        private Label ID_Emprunte;
        private Panel panel1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Panel panel2;
        private TextBox textBox1;
        private System.Windows.Forms.Timer membre_timer;
    }
}