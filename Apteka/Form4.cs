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
using System.Xml;

namespace Apteka
{
    public partial class Form4 : Form
    {
        public Form4()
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
            da = new SqlDataAdapter("SELECT * FROM Postavshik", con);
            SqlCommandBuilder commandBuilder = new SqlCommandBuilder(da);

            ds = new DataSet();
            con.Open();
            da.Fill(ds, "Postavshik");

            postavshikDataGridView.DataSource = ds.Tables["Postavshik"];

            postavshikDataGridView.Columns[0].HeaderText = "ID Поставщика";
            postavshikDataGridView.Columns[1].HeaderText = "Название";
            postavshikDataGridView.Columns[2].HeaderText = "ИНН";
            postavshikDataGridView.Columns[3].HeaderText = "Номер";
            postavshikDataGridView.Columns[4].HeaderText = "Адрес";
            con.Close();
        }

        void vidimost()
        {
            nameTextBox.Text = "";
            iNNTextBox.Text = "";
            nomerTextBox.Text = "";
            adresTextBox.Text = "";
        }

        private void postavshikBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.postavshikBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.database2DataSet);

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            Get_List();
            vidimost();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "INSERT INTO Postavshik (Name, INN, Nomer, Adres) " +
                "VALUES (@Name, @INN, @Nomer, @Adres)";
            cmd.Parameters.AddWithValue("@Name", nameTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@INN", iNNTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Nomer", nomerTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Adres", adresTextBox.Text.Trim());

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
            if (postavshikDataGridView.CurrentRow != null)
            {
                cmd.CommandText = " delete from Postavshik where id_postavshika = " + postavshikDataGridView[0, postavshikDataGridView.CurrentRow.Index].Value.ToString(); ;

                DialogResult rezalt = MessageBox.Show("Удалить поставщика? ", "    УДАЛЕНИЕ",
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
            if (postavshikDataGridView.CurrentRow == null) return;

            int id = Convert.ToInt32(postavshikDataGridView.CurrentRow.Cells[0].Value);

            cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "UPDATE Postavshik SET Name=@Name, INN=@INN, Nomer=@Nomer, Adres=@Adres";

            cmd.Parameters.AddWithValue("@Name", nameTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@INN", iNNTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Nomer", nomerTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Adres", adresTextBox.Text.Trim());

            cmd.ExecuteNonQuery();
            con.Close();

            Get_List();
            vidimost();
        }

        private void nomerLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
