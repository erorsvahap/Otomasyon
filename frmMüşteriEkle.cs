using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Otomasyon
{
    public partial class frmMüşteriEkle : Form
    {
        arackiralama arackiralama  =    new arackiralama();

        public frmMüşteriEkle()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string cumle = "insert into müşteri(adsoyad,tc,adres,tel,mail) values (@adsoyad,@tc,@adres,@tel,@mail)";
            SqlCommand komut2 = new SqlCommand();
            komut2.Parameters.AddWithValue("@adsoyad", txtbAdsoyad.Text);
            komut2.Parameters.AddWithValue("@tc", txtbTC.Text);
            komut2.Parameters.AddWithValue("@adres", txtbAdres.Text);
            komut2.Parameters.AddWithValue("@tel", txtbTel.Text);
            komut2.Parameters.AddWithValue("@mail", txtbMail.Text);
            arackiralama.ekle_sil_güncelle(komut2,cumle);
            foreach (Control item in Controls) if (item is TextBox) item.Text = "";

        }

        private void frmMüşteriEkle_Load(object sender, EventArgs e)
        {

        }
    }
}
