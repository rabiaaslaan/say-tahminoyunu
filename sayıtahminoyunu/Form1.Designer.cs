namespace sayıtahminoyunu
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            tbxKullaniciAdi = new TextBox();
            tbxParola = new TextBox();
            btnGiris = new Button();
            btnUyeol = new Button();
            label4 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bell MT", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.IndianRed;
            label1.Location = new Point(217, 75);
            label1.Name = "label1";
            label1.Size = new Size(344, 69);
            label1.TabIndex = 0;
            label1.Text = "Hoşgeldiniz!";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(196, 207);
            label2.Name = "label2";
            label2.Size = new Size(124, 28);
            label2.TabIndex = 1;
            label2.Text = "Kullanıcı Adı:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(249, 262);
            label3.Name = "label3";
            label3.Size = new Size(71, 28);
            label3.TabIndex = 2;
            label3.Text = "Parola:";
            // 
            // tbxKullaniciAdi
            // 
            tbxKullaniciAdi.Location = new Point(344, 208);
            tbxKullaniciAdi.Name = "tbxKullaniciAdi";
            tbxKullaniciAdi.Size = new Size(194, 27);
            tbxKullaniciAdi.TabIndex = 3;
            // 
            // tbxParola
            // 
            tbxParola.Location = new Point(344, 266);
            tbxParola.Name = "tbxParola";
            tbxParola.PasswordChar = '*';
            tbxParola.Size = new Size(194, 27);
            tbxParola.TabIndex = 4;
            // 
            // btnGiris
            // 
            btnGiris.BackColor = Color.LavenderBlush;
            btnGiris.Location = new Point(421, 335);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(117, 40);
            btnGiris.TabIndex = 5;
            btnGiris.Text = "Giriş Yap";
            btnGiris.UseVisualStyleBackColor = false;
            btnGiris.Click += btnGiris_Click;
            // 
            // btnUyeol
            // 
            btnUyeol.BackColor = Color.PaleVioletRed;
            btnUyeol.Location = new Point(421, 416);
            btnUyeol.Name = "btnUyeol";
            btnUyeol.Size = new Size(117, 40);
            btnUyeol.TabIndex = 6;
            btnUyeol.Text = "Üye Ol";
            btnUyeol.UseVisualStyleBackColor = false;
            btnUyeol.Click += btnUyeol_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Symbol", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.PaleVioletRed;
            label4.Location = new Point(217, 417);
            label4.Name = "label4";
            label4.Size = new Size(187, 31);
            label4.TabIndex = 7;
            label4.Text = "Hemen üye olun!";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Pink;
            ClientSize = new Size(797, 519);
            Controls.Add(label4);
            Controls.Add(btnUyeol);
            Controls.Add(btnGiris);
            Controls.Add(tbxParola);
            Controls.Add(tbxKullaniciAdi);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox tbxKullaniciAdi;
        private TextBox tbxParola;
        private Button btnGiris;
        private Button btnUyeol;
        private Label label4;
    }
}
