namespace sayıtahminoyunu
{
    partial class Form2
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
            btnCikis = new Button();
            tbxtahmin = new TextBox();
            label1 = new Label();
            btntahminet = new Button();
            label2 = new Label();
            grphane = new GroupBox();
            rbtnbes = new RadioButton();
            rbtndort = new RadioButton();
            rbtnuc = new RadioButton();
            lblEnYuksekSkorlar = new Label();
            label4 = new Label();
            btnbir = new Button();
            btniki = new Button();
            btnuc = new Button();
            btndort = new Button();
            btnbes = new Button();
            stnsifir = new Button();
            btndokuz = new Button();
            btnsekiz = new Button();
            btnyedi = new Button();
            btnalti = new Button();
            btnsil = new Button();
            label3 = new Label();
            listBox1 = new ListBox();
            label5 = new Label();
            grphane.SuspendLayout();
            SuspendLayout();
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.Orchid;
            btnCikis.Location = new Point(912, 653);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(94, 29);
            btnCikis.TabIndex = 0;
            btnCikis.Text = "Çıkış Yap";
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += btnCikis_Click;
            // 
            // tbxtahmin
            // 
            tbxtahmin.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            tbxtahmin.Location = new Point(450, 341);
            tbxtahmin.Name = "tbxtahmin";
            tbxtahmin.Size = new Size(125, 43);
            tbxtahmin.TabIndex = 1;
            tbxtahmin.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bell MT", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(350, 258);
            label1.Name = "label1";
            label1.Size = new Size(337, 42);
            label1.TabIndex = 2;
            label1.Text = "Haydi tahmine başla!";
            // 
            // btntahminet
            // 
            btntahminet.BackColor = Color.Pink;
            btntahminet.Location = new Point(450, 470);
            btntahminet.Name = "btntahminet";
            btntahminet.Size = new Size(125, 41);
            btntahminet.TabIndex = 3;
            btntahminet.Text = "TAHMİN ET!";
            btntahminet.UseVisualStyleBackColor = false;
            btntahminet.Click += btntahminet_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Bell MT", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(323, 40);
            label2.Name = "label2";
            label2.Size = new Size(376, 31);
            label2.TabIndex = 7;
            label2.Text = "Kaç haneli oynamak istiyorsun?";
            // 
            // grphane
            // 
            grphane.Controls.Add(rbtnbes);
            grphane.Controls.Add(rbtndort);
            grphane.Controls.Add(rbtnuc);
            grphane.Location = new Point(314, 95);
            grphane.Name = "grphane";
            grphane.Size = new Size(394, 125);
            grphane.TabIndex = 8;
            grphane.TabStop = false;
            grphane.Enter += grphane_Enter;
            // 
            // rbtnbes
            // 
            rbtnbes.AutoSize = true;
            rbtnbes.Location = new Point(146, 85);
            rbtnbes.Name = "rbtnbes";
            rbtnbes.Size = new Size(85, 24);
            rbtnbes.TabIndex = 2;
            rbtnbes.TabStop = true;
            rbtnbes.Text = "5 Haneli";
            rbtnbes.UseVisualStyleBackColor = true;
            rbtnbes.CheckedChanged += rbhane_CheckedChanged;
            // 
            // rbtndort
            // 
            rbtndort.AutoSize = true;
            rbtndort.Location = new Point(242, 34);
            rbtndort.Name = "rbtndort";
            rbtndort.Size = new Size(85, 24);
            rbtndort.TabIndex = 1;
            rbtndort.TabStop = true;
            rbtndort.Text = "4 Haneli";
            rbtndort.UseVisualStyleBackColor = true;
            rbtndort.CheckedChanged += rbhane_CheckedChanged;
            // 
            // rbtnuc
            // 
            rbtnuc.AutoSize = true;
            rbtnuc.Checked = true;
            rbtnuc.Location = new Point(36, 34);
            rbtnuc.Name = "rbtnuc";
            rbtnuc.Size = new Size(85, 24);
            rbtnuc.TabIndex = 0;
            rbtnuc.TabStop = true;
            rbtnuc.Text = "3 Haneli";
            rbtnuc.UseVisualStyleBackColor = true;
            rbtnuc.CheckedChanged += rbhane_CheckedChanged;
            // 
            // lblEnYuksekSkorlar
            // 
            lblEnYuksekSkorlar.Location = new Point(865, 40);
            lblEnYuksekSkorlar.Name = "lblEnYuksekSkorlar";
            lblEnYuksekSkorlar.Size = new Size(141, 156);
            lblEnYuksekSkorlar.TabIndex = 9;
            lblEnYuksekSkorlar.Text = "label3";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Bell MT", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(865, 9);
            label4.Name = "label4";
            label4.Size = new Size(145, 20);
            label4.TabIndex = 10;
            label4.Text = "En Yüksek Skorlar!";
            // 
            // btnbir
            // 
            btnbir.Location = new Point(688, 452);
            btnbir.Name = "btnbir";
            btnbir.Size = new Size(40, 40);
            btnbir.TabIndex = 11;
            btnbir.Text = "1";
            btnbir.UseVisualStyleBackColor = true;
            btnbir.Click += RakamButon_Click;
            // 
            // btniki
            // 
            btniki.Location = new Point(747, 452);
            btniki.Name = "btniki";
            btniki.Size = new Size(40, 40);
            btniki.TabIndex = 12;
            btniki.Text = "2";
            btniki.UseVisualStyleBackColor = true;
            btniki.Click += RakamButon_Click;
            // 
            // btnuc
            // 
            btnuc.Location = new Point(807, 451);
            btnuc.Name = "btnuc";
            btnuc.Size = new Size(40, 40);
            btnuc.TabIndex = 13;
            btnuc.Text = "3";
            btnuc.UseVisualStyleBackColor = true;
            btnuc.Click += RakamButon_Click;
            // 
            // btndort
            // 
            btndort.Location = new Point(871, 452);
            btndort.Name = "btndort";
            btndort.Size = new Size(40, 40);
            btndort.TabIndex = 14;
            btndort.Text = "4";
            btndort.UseVisualStyleBackColor = true;
            btndort.Click += RakamButon_Click;
            // 
            // btnbes
            // 
            btnbes.Location = new Point(935, 452);
            btnbes.Name = "btnbes";
            btnbes.Size = new Size(40, 40);
            btnbes.TabIndex = 15;
            btnbes.Text = "5";
            btnbes.UseVisualStyleBackColor = true;
            btnbes.Click += RakamButon_Click;
            // 
            // stnsifir
            // 
            stnsifir.Location = new Point(935, 510);
            stnsifir.Name = "stnsifir";
            stnsifir.Size = new Size(40, 40);
            stnsifir.TabIndex = 20;
            stnsifir.Text = "0";
            stnsifir.UseVisualStyleBackColor = true;
            stnsifir.Click += RakamButon_Click;
            // 
            // btndokuz
            // 
            btndokuz.Location = new Point(871, 510);
            btndokuz.Name = "btndokuz";
            btndokuz.Size = new Size(40, 40);
            btndokuz.TabIndex = 19;
            btndokuz.Text = "9";
            btndokuz.UseVisualStyleBackColor = true;
            btndokuz.Click += RakamButon_Click;
            // 
            // btnsekiz
            // 
            btnsekiz.Location = new Point(807, 509);
            btnsekiz.Name = "btnsekiz";
            btnsekiz.Size = new Size(40, 40);
            btnsekiz.TabIndex = 18;
            btnsekiz.Text = "8";
            btnsekiz.UseVisualStyleBackColor = true;
            btnsekiz.Click += RakamButon_Click;
            // 
            // btnyedi
            // 
            btnyedi.Location = new Point(747, 510);
            btnyedi.Name = "btnyedi";
            btnyedi.Size = new Size(40, 40);
            btnyedi.TabIndex = 17;
            btnyedi.Text = "7";
            btnyedi.UseVisualStyleBackColor = true;
            btnyedi.Click += RakamButon_Click;
            // 
            // btnalti
            // 
            btnalti.Location = new Point(688, 510);
            btnalti.Name = "btnalti";
            btnalti.Size = new Size(40, 40);
            btnalti.TabIndex = 16;
            btnalti.Text = "6";
            btnalti.UseVisualStyleBackColor = true;
            btnalti.Click += RakamButon_Click;
            // 
            // btnsil
            // 
            btnsil.Location = new Point(790, 573);
            btnsil.Name = "btnsil";
            btnsil.Size = new Size(94, 29);
            btnsil.TabIndex = 21;
            btnsil.Text = "Sil";
            btnsil.UseVisualStyleBackColor = true;
            btnsil.Click += btnsil_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Bell MT", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(711, 399);
            label3.Name = "label3";
            label3.Size = new Size(223, 23);
            label3.TabIndex = 22;
            label3.Text = "Klavyesi Olmayanlar İçin;";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(75, 298);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(187, 304);
            listBox1.TabIndex = 23;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(110, 93);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 24;
            label5.Text = "label5";
            label5.Visible = false;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(1022, 694);
            Controls.Add(label5);
            Controls.Add(listBox1);
            Controls.Add(label3);
            Controls.Add(btnsil);
            Controls.Add(stnsifir);
            Controls.Add(btndokuz);
            Controls.Add(btnsekiz);
            Controls.Add(btnyedi);
            Controls.Add(btnalti);
            Controls.Add(btnbes);
            Controls.Add(btndort);
            Controls.Add(btnuc);
            Controls.Add(btniki);
            Controls.Add(btnbir);
            Controls.Add(label4);
            Controls.Add(lblEnYuksekSkorlar);
            Controls.Add(grphane);
            Controls.Add(label2);
            Controls.Add(btntahminet);
            Controls.Add(label1);
            Controls.Add(tbxtahmin);
            Controls.Add(btnCikis);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            grphane.ResumeLayout(false);
            grphane.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCikis;
        private TextBox tbxtahmin;
        private Label label1;
        private Button btntahminet;
        private Label label2;
        private GroupBox grphane;
        private RadioButton rbtnbes;
        private RadioButton rbtndort;
        private RadioButton rbtnuc;
        private Label lblEnYuksekSkorlar;
        private Label label4;
        private Button btnbir;
        private Button btniki;
        private Button btnuc;
        private Button btndort;
        private Button btnbes;
        private Button stnsifir;
        private Button btndokuz;
        private Button btnsekiz;
        private Button btnyedi;
        private Button btnalti;
        private Button btnsil;
        private Label label3;
        private ListBox listBox1;
        private Label label5;
    }
}