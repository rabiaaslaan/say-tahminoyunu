namespace sayıtahminoyunu
{
    partial class FrmKayit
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            tbxKayitAd = new TextBox();
            tbxKayitSoyad = new TextBox();
            tbxKayitTel = new TextBox();
            tbxKayitEposta = new TextBox();
            tbxKayitKullaniciAdi = new TextBox();
            mtbxKayitParola = new MaskedTextBox();
            label7 = new Label();
            btnKayitOl = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Symbol", 13.8F);
            label1.Location = new Point(190, 118);
            label1.Name = "label1";
            label1.Size = new Size(48, 31);
            label1.TabIndex = 0;
            label1.Text = "Ad:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Symbol", 13.8F);
            label2.Location = new Point(157, 183);
            label2.Name = "label2";
            label2.Size = new Size(81, 31);
            label2.TabIndex = 1;
            label2.Text = "Soyad:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Symbol", 13.8F);
            label3.Location = new Point(144, 246);
            label3.Name = "label3";
            label3.Size = new Size(94, 31);
            label3.TabIndex = 2;
            label3.Text = "Telefon:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Symbol", 13.8F);
            label4.Location = new Point(144, 305);
            label4.Name = "label4";
            label4.Size = new Size(97, 31);
            label4.TabIndex = 3;
            label4.Text = "E-posta:";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Symbol", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(92, 439);
            label5.Name = "label5";
            label5.Size = new Size(146, 31);
            label5.TabIndex = 4;
            label5.Text = "Kullanıcı Adı:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Symbol", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(144, 494);
            label6.Name = "label6";
            label6.Size = new Size(83, 31);
            label6.TabIndex = 5;
            label6.Text = "Parola:";
            // 
            // tbxKayitAd
            // 
            tbxKayitAd.Location = new Point(258, 124);
            tbxKayitAd.Name = "tbxKayitAd";
            tbxKayitAd.Size = new Size(208, 27);
            tbxKayitAd.TabIndex = 6;
            // 
            // tbxKayitSoyad
            // 
            tbxKayitSoyad.Location = new Point(258, 183);
            tbxKayitSoyad.Name = "tbxKayitSoyad";
            tbxKayitSoyad.Size = new Size(208, 27);
            tbxKayitSoyad.TabIndex = 7;
            // 
            // tbxKayitTel
            // 
            tbxKayitTel.Location = new Point(258, 246);
            tbxKayitTel.Name = "tbxKayitTel";
            tbxKayitTel.Size = new Size(208, 27);
            tbxKayitTel.TabIndex = 8;
            // 
            // tbxKayitEposta
            // 
            tbxKayitEposta.Location = new Point(258, 311);
            tbxKayitEposta.Name = "tbxKayitEposta";
            tbxKayitEposta.Size = new Size(208, 27);
            tbxKayitEposta.TabIndex = 9;
            // 
            // tbxKayitKullaniciAdi
            // 
            tbxKayitKullaniciAdi.Location = new Point(258, 439);
            tbxKayitKullaniciAdi.Name = "tbxKayitKullaniciAdi";
            tbxKayitKullaniciAdi.Size = new Size(208, 27);
            tbxKayitKullaniciAdi.TabIndex = 10;
            // 
            // mtbxKayitParola
            // 
            mtbxKayitParola.Location = new Point(258, 500);
            mtbxKayitParola.Name = "mtbxKayitParola";
            mtbxKayitParola.PasswordChar = '*';
            mtbxKayitParola.Size = new Size(208, 27);
            mtbxKayitParola.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Bell MT", 25.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(246, 32);
            label7.Name = "label7";
            label7.Size = new Size(206, 49);
            label7.TabIndex = 12;
            label7.Text = "Üye Olun!";
            // 
            // btnKayitOl
            // 
            btnKayitOl.Location = new Point(302, 579);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(107, 40);
            btnKayitOl.TabIndex = 13;
            btnKayitOl.Text = "Kayıt Ol";
            btnKayitOl.UseVisualStyleBackColor = true;
            btnKayitOl.Click += btnKayitOl_Click;
            // 
            // FrmKayit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(681, 672);
            Controls.Add(btnKayitOl);
            Controls.Add(label7);
            Controls.Add(mtbxKayitParola);
            Controls.Add(tbxKayitKullaniciAdi);
            Controls.Add(tbxKayitEposta);
            Controls.Add(tbxKayitTel);
            Controls.Add(tbxKayitSoyad);
            Controls.Add(tbxKayitAd);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmKayit";
            Text = "Form3";
            Load += FrmKayit_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox tbxKayitAd;
        private TextBox tbxKayitSoyad;
        private TextBox tbxKayitTel;
        private TextBox tbxKayitEposta;
        private TextBox tbxKayitKullaniciAdi;
        private MaskedTextBox mtbxKayitParola;
        private Label label7;
        private Button btnKayitOl;
    }
}