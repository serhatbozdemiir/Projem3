using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Uygulama4_İ.Ö_
{
    class serhat
    {
        
        SqlConnection bag = new SqlConnection(@"server=DESKTOP-3QIC4LA\SQLEXPRESS;initial catalog=hastanerandevu;integrated security=true");
        public void randevu_al(string hasta, string tc, string doktorno, string tarih, string saatno)
        {
            string sql = "insert into randevular (hasta,tc,doktorno,tarih,saatno) values ('" + hasta + "','" + tc + "','" + doktorno + "','" + tarih + "','" + saatno + "')";
            SqlCommand komut = new SqlCommand(sql, bag);
            bag.Open();
            komut.ExecuteNonQuery();
            MessageBox.Show("Randevu kaydedildi");
            bag.Close();
        }

        public void lblistele(string sql, ListBox lb)
        {
            SqlDataAdapter da = new SqlDataAdapter(sql, bag);
            DataTable tablo = new DataTable();
            da.Fill(tablo);
            lb.DataSource = tablo;
            lb.ValueMember = tablo.Columns[0].ColumnName;
            lb.DisplayMember = tablo.Columns[1].ColumnName;
        }

        
        public void lblistele2(DataGridView dgv)
        {
            SqlConnection bag = new SqlConnection(@"server=DESKTOP-3QIC4LA\SQLEXPRESS;initial catalog=hastanerandevu;integrated security=true");


            string sql = "select * from randevular order by tarih";
            

            SqlDataAdapter da = new SqlDataAdapter(sql, bag);
            DataTable tablo = new DataTable();
            da.Fill(tablo);
            dgv.DataSource = tablo;
        }
    }
}
