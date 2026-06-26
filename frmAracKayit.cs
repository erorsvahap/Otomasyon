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
    public partial class frmAracKayit : Form
    {
        arackiralama arackiralama = new arackiralama();


        public frmAracKayit()
        {
            InitializeComponent();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void frmAracKayit_Load(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            pictureBox1.ImageLocation= openFileDialog1.FileName;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string cümle = "insert into araçlar(plaka,marka,seri,model,renk,km,yakıt,ücret,resim,tarih,durumu) values(@plaka,@marka,@seri,@model,@renk,@km,@yakıt,@ücret,@resim,@tarih,@durumu)";
            SqlCommand komut2 = new SqlCommand();
            komut2.Parameters.AddWithValue("@plaka",txtbPlaka.Text);
            komut2.Parameters.AddWithValue("@marka", cmbMarka.Text);
            komut2.Parameters.AddWithValue("@seri", cmbSeri.Text);
            komut2.Parameters.AddWithValue("@model",txtbModel.Text);
            komut2.Parameters.AddWithValue("@renk", txtbRenk.Text);
            komut2.Parameters.AddWithValue("@km", int.Parse(txtbKM.Text));
            komut2.Parameters.AddWithValue("@ücret", int.Parse(txtbKira.Text));
            komut2.Parameters.AddWithValue("@resim", pictureBox1.ImageLocation);
            komut2.Parameters.AddWithValue("@tarih", DateTime.Now.ToString());
            komut2.Parameters.AddWithValue("@durum", "BOŞ");

            arackiralama.ekle_sil_güncelle(komut2, cümle);
            cmbSeri.Items.Clear();
            foreach (Control item in Controls) if (item is TextBox) item.Text = "";
            foreach (Control item in Controls) if (item is ComboBox) item.Text = "";




        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {
                cmbSeri.Items.Clear();
                if (cmbMarka.SelectedIndex == 0)
                {
                    cmbSeri.Items.Add("Astra");
                    cmbSeri.Items.Add("Vectra");
                    cmbSeri.Items.Add("Corsa");
                    
                }

                 else if (cmbSeri.SelectedIndex==1)
                {
                    cmbSeri.Items.Add("Megan");
                    cmbSeri.Items.Add("Clio");

                }
                else if(cmbSeri.SelectedIndex == 2)
                {
                    cmbSeri.Items.Add("Linea");
                    cmbSeri.Items.Add("Egea");
                }
                else if(cmbSeri.SelectedIndex == 3)
                {
                    cmbSeri.Items.Add("Fiesta");
                    cmbSeri.Items.Add("Focus");
                    cmbSeri.Items.Add("Corsa");

                }
            }
            catch 
            {

                
            }
           
        }
    }
}
