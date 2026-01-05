using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

namespace sayıtahminoyunu
{
    public partial class Form2 : Form
    {
        string gizlisayi;    //gizli tahmin edilecek sayı
        Random rnd = new Random();  
        Label[] lblRenkler;  //sayı hanelerini temsil eden label dizisi
        int haneSayisi = 3;
        DateTime oyunBaslangic;  //süreyi hesaplamak için oyuna başlama zamanı
        int puan = 0;
        public string kullaniciAdi;   //giriş yapan kullanıcı bilgileri çünkü skorla beraber vt ye eklenecek
        public int kullaniciID;

        void KaydetSkor(TimeSpan sure)  //skoru veritabanına kaydeden metot
        {
            string connStr = @"Data Source=.;Initial Catalog=oyunDB;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                string sql = @"INSERT INTO skorr (kullaniciID, sure) 
                       VALUES (@kullaniciID, @sure)"; //skoru vtye eklemek için ınsert komutu
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@kullaniciID", kullaniciID);
                    cmd.Parameters.AddWithValue("@sure", (int)sure.TotalSeconds); //parametreleri alır
                    cmd.ExecuteNonQuery();  //sorguyu çalıştırır
                }
            }
        }
        void EnYuksekSkorlariGoster()  //en iyi 5 skoru göstermek için metot
        {
            string connStr = @"Data Source=.;Initial Catalog=oyunDB;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                string sql = @"select top 5 k.kullaniciadi, s.sure
                       from skorr s
                      inner join kullanici k ON s.kullaniciID = k.kullaniciID
                       order by s.sure asc"; // Süre en düşük olan en iyi skor.
                                             // kullanıcı adı ve süeryi çeker süreye göre sıralar

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        lblEnYuksekSkorlar.Text = ""; // Önce temizliyoruz
                        int sira = 1;
                        while (reader.Read()) //her satırı okuyup labela yazar
                        {
                            string kullaniciAdi = reader["kullaniciadi"].ToString();
                            int sure = Convert.ToInt32(reader["sure"]);
                            lblEnYuksekSkorlar.Text += $"{sira}. {kullaniciAdi} - {sure} sn\n";
                            sira++;
                        }
                    }
                }
            }
        }

        void LabelOlustur() //tahm,n renklerini gösterebilmek için metot
        {
            if (lblRenkler != null) //esksi label varsa kaldırıyoruz
            {
                foreach (var lbl in lblRenkler)
                    this.Controls.Remove(lbl);
            }

            lblRenkler = new Label[haneSayisi]; //yeni label dizisi oluşturuyoruz

            int labelBoyut = 40; //labelın boyutu
            int aralik = 15; //iki label arası boşluk
            int toplamGenislik = haneSayisi * labelBoyut + (haneSayisi - 1) * aralik;
            int baslangicX = (this.ClientSize.Width - toplamGenislik) / 2;
            int y = 405;

            for (int i = 0; i < haneSayisi; i++) //bu döngü labelları oluşturup ekrana yazar
            {
                lblRenkler[i] = new Label();
                lblRenkler[i].Size = new Size(labelBoyut, labelBoyut);
                lblRenkler[i].Location = new Point(baslangicX + i * (labelBoyut + aralik), y);
                lblRenkler[i].BackColor = Color.LightGray;//başlangıç rengi
                lblRenkler[i].TextAlign = ContentAlignment.MiddleCenter;
                lblRenkler[i].Font = new Font("Segoe UI", 16, FontStyle.Bold);
                this.Controls.Add(lblRenkler[i]);
            }
        }


        public Form2()
        {
            InitializeComponent();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Form1 giris = new Form1(); //çıkış btonuna batığında oyun formu kapanır
            giris.Show(); //giriş ekranı açılır
            this.Close();
        }
        void rastgelesayiuret() //kullanıcının bilmesi gereken sayı rastgele oluşturulur
        {
            int min = (int)Math.Pow(10, haneSayisi - 1);
            int max = (int)Math.Pow(10, haneSayisi);
            gizlisayi = rnd.Next(min, max).ToString();
        }
        private void Form2_Load(object sender, EventArgs e)
        {
            //form açıldığında bu metotlar tek tek çalışır
            LabelOlustur(); //kaç haneliyse ona göre label oluşur
            rastgelesayiuret(); //sayı üretilir
            oyunBaslangic = DateTime.Now; // başlangıç zamanı tututlur
            EnYuksekSkorlariGoster(); //en iyi skorlar sağ üstte göstrilir
            this.AcceptButton = btntahminet;
        }

        private void btntahminet_Click(object sender, EventArgs e)
        {
           //label5.Text=(gizlisayi.ToString());
            string tahmin = tbxtahmin.Text;
            
            if (tahmin.Length != haneSayisi)  //hane sayısı kontrolü yapıyoruz
            {
                MessageBox.Show($"Lütfen {haneSayisi} haneli bir sayı giriniz!");
                return;
            }

            for (int i = 0; i < haneSayisi; i++)//haneler kontrol ediliyor ona göre labelların rengi değşiyor
            {
                if (tahmin[i] == gizlisayi[i])
                {
                    lblRenkler[i].BackColor = Color.Green; //doğruysa
                    lblRenkler[i].Text = tahmin[i].ToString();
                }
                else if (gizlisayi.Contains(tahmin[i]))
                {
                    lblRenkler[i].BackColor = Color.Yellow; // içinde var ama yeri yanlışsa
                    lblRenkler[i].Text = tahmin[i].ToString();
                }
                else
                {
                    lblRenkler[i].BackColor = Color.Red; //sayı hiç yoksa
                    lblRenkler[i].Text = tahmin[i].ToString();
                }
            }
            if (tahmin == gizlisayi)//tahmin eğer doğruysa
            {
                TimeSpan sure = DateTime.Now - oyunBaslangic;
                MessageBox.Show($"Tebrikler! Doğru tahmin.\nSüre: {sure.Seconds} saniye");

           
                KaydetSkor(sure); // Veritabanına kaydet
                EnYuksekSkorlariGoster(); // skor tablosunu güncelle
                rastgelesayiuret();// yeni sayı üret tekrar
                LabelOlustur();//ona göre label yenile

             
            }


            listBox1.Items.Add(tbxtahmin.Text);
            tbxtahmin.Clear();
            //// if (lblRenkler[0] ==)
            // listBox1.Items.Add(lblRenkler[0].Text);
            // listBox1.Items.Add(lblRenkler[1].Text);
            // listBox1.Items.Add(lblRenkler[2].Text);
            for (int i = 0; i < haneSayisi; i++)
            {
                char rakam = tahmin[i];

                if (rakam == gizlisayi[i])
                {
                    lblRenkler[i].BackColor = Color.Green;
                    lblRenkler[i].Text = rakam.ToString();

                    listBox1.Items.Add(rakam+"Doğru yerde");
                }
                else if (gizlisayi.Contains(rakam))
                {
                    lblRenkler[i].BackColor = Color.Yellow;
                    lblRenkler[i].Text = rakam.ToString();

                    listBox1.Items.Add(rakam +" Var ama yeri yanlış");
                }
                else
                {
                    lblRenkler[i].BackColor = Color.Red;
                    lblRenkler[i].Text = rakam.ToString();

                    listBox1.Items.Add(rakam+"Yok");
                }
            }


        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void rbhane_CheckedChanged(object sender, EventArgs e)//hane seçimi değştiğinde bu kod haesayisi ni günceller
        {
            if (rbtnuc.Checked)
                haneSayisi = 3;
            else if (rbtndort.Checked)
                haneSayisi = 4;
            else if (rbtnbes.Checked)
                haneSayisi = 5;

            rastgelesayiuret();  // Her seçimde yeni gizli sayı üret
            LabelOlustur();


        }

        private void grphane_Enter(object sender, EventArgs e)
        {
            //sanal klavyede buttonlara basınca textboxa ekliyor
        }

        private void RakamButon_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string rakam = btn.Text;

            if (tbxtahmin.Text.Length >= haneSayisi) //kontrol yapıyoruz hane sayısını aşmasın diye
                return;
            tbxtahmin.Text += rakam;
        }

        private void btnsil_Click(object sender, EventArgs e)
        {
            if (tbxtahmin.Text.Length > 0)  //silme butonu
            {
                tbxtahmin.Text=tbxtahmin.Text.Substring(0,tbxtahmin.Text.Length - 1);
            }
        }
    }
}

