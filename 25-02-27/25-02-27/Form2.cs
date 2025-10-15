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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        void guncelle()
        {
            DataTable tablo = new DataTable();
            OleDbDataAdapter adaptor = new OleDbDataAdapter("SELECT * FROM VERILER",Form1.baglan); //yıldızı parantez içine alınca çalışmıyor.
            adaptor.Fill(tablo);
            dataGridView1.DataSource = tablo;


        }
        private void button1_Click(object sender, EventArgs e)
        {
            string sql = "INSERT INTO VERILER(ADI,SOYADI,TARIH)";
            sql += "VALUES(@A,@S,@T)";
            OleDbCommand kaydet = new OleDbCommand(sql, Form1.baglan);
            kaydet.Parameters.Add(new OleDbParameter("@A",textBox1.Text));
            kaydet.Parameters.Add(new OleDbParameter("@S", textBox2.Text));
            kaydet.Parameters.Add(new OleDbParameter("@T",DateTime.Now));

            Form1.baglan.Open();
            kaydet.ExecuteNonQuery();
            Form1.baglan.Close();
            guncelle();

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            guncelle();
        }
    }
}
