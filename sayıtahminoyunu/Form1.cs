using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace sayıtahminoyunu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnUyeol_Click(object sender, EventArgs e)
        {
            FrmKayit frm = new FrmKayit();//eğer üye değilse kayıt formu açılıyor
            frm.Show();
        }
        private void btnGiris_Click(object sender, EventArgs e)
        {
           //kullanıcı adı veya parola kontrol edilir yanlışsa mesaj çıkar
            if (tbxKullaniciAdi.Text == "" || tbxParola.Text == "")
            {
                MessageBox.Show("Boş alan bırakmayınız!");
                return;
            }

            //veri tabanına bağlanabilmek için string değişken tanımladım
            string connStr = @"Data Source=.;Initial Catalog=oyunDb;Integrated Security=True;TrustServerCertificate=True";

            //burada veri tabanı bağlantısı oluştrudum
            using (SqlConnection con = new SqlConnection(connStr))
            {
                //buarda bağlanı açılır.
                con.Open();

               //burada kullanıcı adı ve parolası aynı olan kullanıcıları alır
                string query = @"SELECT kullaniciID FROM kullanici
                         WHERE kullaniciAdi = @kullaniciAdi AND parola = @parola";

                //sql komutları oluşur
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    //kullanıcının textboxa girdiği değer parametre olarak alınır
                    cmd.Parameters.AddWithValue("@kullaniciAdi", tbxKullaniciAdi.Text);
                    //kullanıcının girdiği değer şifrelenerek(hash) parametre olarak alınır
                    cmd.Parameters.AddWithValue("@parola", guvenlik.HashParola(tbxParola.Text));

                    //kodlar çalışıyor ilk sonuç alınır
                    object result = cmd.ExecuteScalar();

                    //eğer kullanıcı varsa yani result değeri boş değilse
                    if (result != null)
                    {
                        //kullanıcı ıd alınır
                        int kullaniciID = Convert.ToInt32(result);

                        //başarılı giriş mesajı ekranda gösterilir
                        MessageBox.Show("Giriş başarılı!");

                        //oyun formu açılır
                        Form2 frm = new Form2();
                        //alınan bilgiler oyun formu(form2) ye gönderilir
                        frm.kullaniciAdi = tbxKullaniciAdi.Text;
                        frm.kullaniciID = kullaniciID;
                        frm.Show();//oyun formu gösterilir
                        this.Hide();//form 1 gizlenir
                    }
                    else     //eğer result boşsa yani kullanıcı bulunamazsa 
                    {
                        MessageBox.Show("Kullanıcı adı veya parola yanlış!");  //bu mesaj ekrana çıakr
                    }
                }
            }
        }
    }
}
