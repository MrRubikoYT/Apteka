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

namespace Apteka
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }
        SqlConnection con;
        SqlDataAdapter da;
        SqlCommand cmd;
        DataSet ds;

        void Get_List()
        {
            con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database2.mdf;Integrated Security=True");
            da = new SqlDataAdapter("SELECT * FROM Prodagi", con);
            SqlCommandBuilder commandBuilder = new SqlCommandBuilder(da);

            ds = new DataSet();
            con.Open();
            da.Fill(ds, "Prodagi");

            prodagiDataGridView.DataSource = ds.Tables["Prodagi"];

            prodagiDataGridView.Columns[0].HeaderText = "ID продажи";
            prodagiDataGridView.Columns[1].HeaderText = "ID лекарства";
            prodagiDataGridView.Columns[2].HeaderText = "Количество";
            prodagiDataGridView.Columns[3].HeaderText = "Цена";
            prodagiDataGridView.Columns[4].HeaderText = "Способ оплаты";
            con.Close();
        }

        void vidimost()
        {
            id_LekarstvaTextBox.Text = "";
            kolichestvoTextBox.Text = "";
            cenaTextBox.Text = "";
            sposob_oplatiTextBox.Text = "";
        }

        private void scladBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.scladBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.database2DataSet);
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            Get_List();
            vidimost();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "INSERT INTO Prodagi (id_Lekarstva, kolichestvo, Cena, Sposob_oplati) " +
                "VALUES (@id_Lekarstva, @kolichestvo, @Cena, @Sposob_oplati)";
            cmd.Parameters.AddWithValue("@id_Lekarstva", id_LekarstvaTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@kolichestvo", kolichestvoTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Cena", cenaTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Sposob_oplati", sposob_oplatiTextBox.Text.Trim());
            cmd.ExecuteNonQuery();
            con.Close();
            Get_List();
            vidimost();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            if (prodagiDataGridView.CurrentRow != null)
            {
                cmd.CommandText = " delete from Prodagi where id_prodagi = " + prodagiDataGridView[0, prodagiDataGridView.CurrentRow.Index].Value.ToString(); ;

                DialogResult rezalt = MessageBox.Show("Удалить продажу? ", "    УДАЛЕНИЕ",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (rezalt == DialogResult.Yes)
                {
                    cmd.ExecuteNonQuery();
                }
                con.Close();
                Get_List();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (prodagiDataGridView.CurrentRow == null) return;

            int id = Convert.ToInt32(prodagiDataGridView.CurrentRow.Cells[0].Value);

            cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "UPDATE Prodagi SET id_Lekarstva=@id_Lekarstva, kolichestvo=@kolichestvo, Cena=@Cena, Sposob_oplati=@Sposob_oplati" +
                " WHERE id_prodagi=@id";

            cmd.Parameters.AddWithValue("@id_Lekarstva", id_LekarstvaTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@kolichestvo", kolichestvoTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Cena", cenaTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Sposob_oplati", sposob_oplatiTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
            con.Close();

            Get_List();
            vidimost();
        }
    }
}
