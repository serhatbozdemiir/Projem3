using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Uygulama4_İ.Ö_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        serhat ma = new serhat();
        private void Form1_Load(object sender, EventArgs e)
        {
            string sql = "select * from poller order by pol";
            ma.lblistele(sql, lbPol);
            ma.lblistele2(dgvlistele);

        }
        private void lbPol_MouseClick(object sender, MouseEventArgs e)
        {
            if (lbPol.SelectedIndex >= 0)
            {
                string sql = "select * from doktorlar where polno=" + lbPol.SelectedValue.ToString();
                ma.lblistele(sql, lbDoktor);
            }
        }


        private void lbPol_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dtTarih_ValueChanged(object sender, EventArgs e)
        {
            if (lbDoktor.SelectedIndex >= 0)
            {
                string doktorno, tarih;
                doktorno = lbDoktor.SelectedValue.ToString();
                tarih = dtTarih.Value.ToShortDateString();
                string sql = "select * from saatler where saatno " + "not in (select saatno from randevular " + "where doktorno=" + doktorno + " and " + "tarih='" + tarih + "')";
                ma.lblistele(sql, lbSaat);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ma.randevu_al(tbHasta.Text, tbTC.Text, lbDoktor.SelectedValue.ToString(), dtTarih.Value.ToShortDateString(), lbSaat.SelectedValue.ToString());
            ma.lblistele2(dgvlistele);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Emin Misiniz ?", "Proğram Kapatılıyor", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (cevap == DialogResult.Yes)
                Application.Exit();
        }
    }
}
