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
    public partial class frmMüşteriListele : Form
    {
        arackiralama arackiralama  =   new arackiralama();

        public frmMüşteriListele()
        {
            InitializeComponent();
        }

        private void frmMüşteriListele_Load(object sender, EventArgs e)
        {
            YenileListele();
        }
        private void YenileListele()
        {
            string cümle = "select *from müşteri";
            SqlDataAdapter adtr2 = new SqlDataAdapter();
            dataGridView1.DataSource = arackiralama.listeleme(adtr2, cümle);
            dataGridView1.Columns[0].HeaderText = "AD SOYAD";
            dataGridView1.Columns[1].HeaderText = "TC";
            dataGridView1.Columns[2].HeaderText = "ADRES";
            dataGridView1.Columns[3].HeaderText = "TEL NO";
            dataGridView1.Columns[4].HeaderText = "MAİL";
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string cümle = "select *from müşteri where tc like '%"+textBox1.Text+"%'";
            SqlDataAdapter adtr2 = new SqlDataAdapter();
            
            dataGridView1.DataSource = arackiralama.listeleme(adtr2, cümle);

        }

        private void btnİptal_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void dataGridView1_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {

            DataGridViewRow satır = dataGridView1.CurrentRow;
            txtbAdsoyad.Text = satır.Cells[0].Value.ToString();
            txtbTC.Text = satır.Cells[1].Value.ToString();
            txtbAdres.Text = satır.Cells[2].Value.ToString();
            txtbTel.Text = satır.Cells[3].Value.ToString();
            txtbMail.Text = satır.Cells[4].Value.ToString();
        }

        private void btnGüncelle_Click(object sender, EventArgs e)
        {
            string cümle = "update müşteri set adsoyad=@adsoyad,tel = @tel,adres=@adres,mail=@mail where tc=@tc";
            SqlCommand komut2=new SqlCommand();

            komut2.Parameters.AddWithValue("@adsoyad", txtbAdsoyad.Text);
            komut2.Parameters.AddWithValue("@tc", txtbTC.Text);
            komut2.Parameters.AddWithValue("@adres", txtbAdres.Text);
            komut2.Parameters.AddWithValue("@tel", txtbTel.Text);
            komut2.Parameters.AddWithValue("@mail", txtbMail.Text);
            arackiralama.ekle_sil_güncelle(komut2, cümle);
            foreach (Control item in Controls) if (item is TextBox) item.Text = "";
            YenileListele();

        }

        private void btnSil_Click(object sender, EventArgs e)
        {

            DataGridViewRow satır = dataGridView1.CurrentRow;
            string cümle =" delete from müşteri where tc='" + satır.Cells["tc"].Value.ToString()+"'";
            SqlCommand komut2 = new SqlCommand();
            arackiralama.ekle_sil_güncelle(komut2, cümle);
            //foreach (Control item in Controls) if (item is TextBox) item.Text = "";
            YenileListele();

        }

        private void label6_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            string cümle = "select *from müşteri where adsoyad like '%" + textBox2.Text + "%'";
            SqlDataAdapter adtr2 = new SqlDataAdapter();

            dataGridView1.DataSource = arackiralama.listeleme(adtr2, cümle);

        }
    }
}
