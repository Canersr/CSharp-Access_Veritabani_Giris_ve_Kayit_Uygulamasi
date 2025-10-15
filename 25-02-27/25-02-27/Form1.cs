using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
namespace _25_02_27
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public static OleDbConnection baglan = new OleDbConnection("Provider=Microsoft.Ace.Oledb.12.0; Data Source=bilgiler.accdb");


        private void button1_Click(object sender, EventArgs e)
        {
            string sql = "SELECT COUNT(*) FROM ADMIN WHERE KULLANICI='"+textBox1.Text.Trim()+"' AND SIFRE='"+textBox2.Text.Trim()+"'";
            OleDbCommand komut = new OleDbCommand(sql, baglan);
            baglan.Open();
            int mevcut = Convert.ToInt32(komut.ExecuteScalar());

            if (mevcut == 1)
            {
                MessageBox.Show("KULLANICI ADI VE SIFRE DOGRULANDI");
                Form2 form2 = new Form2();
                this.Hide();
                form2.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("KULLANICI ADI VEYA SIFRE DOGRULANMADI");
            }
            baglan.Close();
        }
    }
}
