using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using System.Configuration;



namespace sayıtahminoyunu
{
    using System.Data.SqlClient;
    using System.Security.Cryptography;
    using System.Text;

    public partial class FrmKayit : Form
    {

        public FrmKayit()
        {
            InitializeComponent();

        }
        private string HashParola(string parola)        //parolayı güvenli bir eşkilde saklayabilmek için hash metodu
        {                                               //kullanıyoruz.ki parolamız güvenli bir şekilde vt ye kayıt olsun
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(parola));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }



        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            var cs = ConfigurationManager.ConnectionStrings["oyunDbConnection"]; //app.config dosyasından veritabanı bilgilerini alır
            if (cs == null)     // eğer değişken boşsa demek ki bilgileri alamadı
            {
                MessageBox.Show("Bağlantı ayarı bulunamadı ");   //bu mesaj ekrana çıkar
                return;
            }

            string connStr = cs.ConnectionString; 

            using (SqlConnection conn = new SqlConnection(connStr))  //veri tabanı bağlantısı oluşturuyoruz
            {
                //kullanıcının bilgileriini ekleyeceği insert komutu
                string sql = @"INSERT INTO kullanici   
                       (ad, soyad, telefon, eposta, kullaniciadi, parola, kayittarihi)
                       VALUES
                       (@ad, @soyad, @telefon, @eposta, @kullaniciadi, @parola, GETDATE())";

                using (SqlCommand cmd = new SqlCommand(sql, conn))    //sql komutu ile bağlantı yapılır
                {
                    cmd.Parameters.AddWithValue("@ad", tbxKayitAd.Text);
                    cmd.Parameters.AddWithValue("@soyad", tbxKayitSoyad.Text);   //formda textboxatki bilgiler parametre olarak
                    cmd.Parameters.AddWithValue("@telefon", tbxKayitTel.Text);    // alınır
                    cmd.Parameters.AddWithValue("@eposta", tbxKayitEposta.Text);
                    cmd.Parameters.AddWithValue("@kullaniciadi", tbxKayitKullaniciAdi.Text);

                    string hashliParola = HashParola(mtbxKayitParola.Text);    //burada ise girdiğimiz parolayı önce
                    cmd.Parameters.AddWithValue("@parola", hashliParola);      //gizlemek için hashler sonra parametre
                                                                                 //olarak alır 
                    try                                                        
                    {
                        conn.Open(); // veri tabanı bağlantısını açar
                        //MessageBox.Show(conn.Database);
                        cmd.ExecuteNonQuery();  //insert ınto sorgusunu çalıştırır
                        MessageBox.Show("Kayıt başarılı!");
                        this.Hide();  // kayıt formunu gizler
                    }
                    catch (Exception ex) //eğer hata yakalrsa
                    {
                        MessageBox.Show("hata:"+ex.Message);  
                    }
                }
            }

        }
        



        private void FrmKayit_Load(object sender, EventArgs e)
        {

        }
        

    }
}
