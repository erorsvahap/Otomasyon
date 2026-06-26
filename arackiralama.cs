using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//52423075974
namespace Otomasyon
{
    internal class arackiralama
    {

        SqlConnection baglanti = new SqlConnection("Data Source=K1VVO;Initial Catalog=Araç_Otomasyonu;Integrated Security=True");
        DataTable tablo;

        public void ekle_sil_güncelle (SqlCommand komut , string sorgu)
        {
            baglanti.Open ();
            komut.Connection = baglanti;
            komut.CommandText= sorgu;
            komut.ExecuteNonQuery ();   
            baglanti.Close();
            
        }
            public DataTable listeleme (SqlDataAdapter adtr , string sorgu)
            {
             tablo =new DataTable ();
            adtr = new SqlDataAdapter(sorgu,baglanti);
            adtr.Fill (tablo);
            baglanti.Close();
             return tablo;
            }








    }
}
