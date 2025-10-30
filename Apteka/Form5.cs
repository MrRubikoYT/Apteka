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
    public partial class Form5 : Form
    {
        public Form5()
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
            da = new SqlDataAdapter("SELECT * FROM Sclad", con);
            SqlCommandBuilder commandBuilder = new SqlCommandBuilder(da);

            ds = new DataSet();
            con.Open();
            da.Fill(ds, "Sclad");

            scladDataGridView.DataSource = ds.Tables["Sclad"];

            scladDataGridView.Columns[0].HeaderText = "ID Склада";
            scladDataGridView.Columns[1].HeaderText = "Адрес";
            scladDataGridView.Columns[2].HeaderText = "Ответственное лицо";
            scladDataGridView.Columns[3].HeaderText = "Кол-во препоратов";
            scladDataGridView.Columns[4].HeaderText = "ID Поставщика";
            con.Close();
        }

        void vidimost()
        {
            adresTextBox.Text = "";
            otvetstvennoe_licoTextBox.Text = "";
            textBox1.Text = "";
            comboBox1.Text = "";
        }

        private void scladBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.scladBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.database2DataSet);

        }

        private void Form5_Load(object sender, EventArgs e)
        {
            Get_List();
            vidimost();
            LoadPostavshika();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "INSERT INTO Sclad (Adres, Otvetstvennoe_lico, Zapasi, id_postavshika) " +
                "VALUES (@Adres, @Otvetstvennoe_lico, @Zapasi, @id_postavshika)";
            cmd.Parameters.AddWithValue("@Adres", adresTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Otvetstvennoe_lico", otvetstvennoe_licoTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Zapasi", textBox1.Text.Trim());
            cmd.Parameters.AddWithValue("@id_postavshika", comboBox1.Text);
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
            if (scladDataGridView.CurrentRow != null)
            {
                cmd.CommandText = " delete from Sclad where id_sklada = " + scladDataGridView[0, scladDataGridView.CurrentRow.Index].Value.ToString(); ;

                DialogResult rezalt = MessageBox.Show("Удалить склад? ", "    УДАЛЕНИЕ",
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
            if (scladDataGridView.CurrentRow == null) return;

            int id = Convert.ToInt32(scladDataGridView.CurrentRow.Cells[0].Value);

            cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "UPDATE Sclad SET Adres=@Adres, Otvetstvennoe_lico=@Otvetstvennoe_lico, Zapasi=@Zapasi, id_postavshika=@id_postavshika" +
                " WHERE id_sklada=@id";

            cmd.Parameters.AddWithValue("@Adres", adresTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Otvetstvennoe_lico", otvetstvennoe_licoTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Zapasi", textBox1.Text.Trim());
            cmd.Parameters.AddWithValue("@id_postavshika", comboBox1.Text);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
            con.Close();

            Get_List();
            vidimost();
        }
        void LoadPostavshika()
        {
            comboBox1.Items.Clear();

            using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database2.mdf;Integrated Security=True"))
            {
                SqlCommand cmd = new SqlCommand("SELECT Id_postavshika FROM Postavshik", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    comboBox1.Items.Add(reader["Id_postavshika"].ToString());
                }

                reader.Close();
            }
        }
    }
}
