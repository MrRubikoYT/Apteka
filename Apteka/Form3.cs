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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Excel = Microsoft.Office.Interop.Excel;
using System.Data.SqlClient;


namespace Apteka
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
        SqlConnection con;
        SqlDataAdapter da;
        SqlCommand cmd;
        DataSet ds;
        private Excel.Application excelapp; // создание экземпляра приложения Excel
        private Excel.Window excelWindow;   // управление окном Excel
        private Excel.Worksheet excelsheets; // Создаём экземпляр листа Excel
        private Excel.Workbook excelappworkbooks; // Создаём экземпляр рабочий книги Excel


        void Get_List()
        {
            con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database2.mdf;Integrated Security=True");
            da = new SqlDataAdapter("SELECT * FROM Lekarstva", con);
            SqlCommandBuilder commandBuilder = new SqlCommandBuilder(da);

            ds = new DataSet();
            con.Open();
            da.Fill(ds, "Lekarstva");

            lekarstvaDataGridView.DataSource = ds.Tables["Lekarstva"];

            lekarstvaDataGridView.Columns[0].HeaderText = "ID Лекарства";
            lekarstvaDataGridView.Columns[1].HeaderText = "Название";
            lekarstvaDataGridView.Columns[2].HeaderText = "Код";
            lekarstvaDataGridView.Columns[3].HeaderText = "Форма";
            lekarstvaDataGridView.Columns[4].HeaderText = "Дозировка(шт.)";
            lekarstvaDataGridView.Columns[5].HeaderText = "Производитель";
            lekarstvaDataGridView.Columns[6].HeaderText = "Срок годностив(г.)";
            lekarstvaDataGridView.Columns[7].HeaderText = "Цена (руб.)";
            con.Close();
        }

        void vidimost()
        {
            nameTextBox.Text = "";
            kodTextBox.Text = ""; 
            formaTextBox.Text = "";
            dozirovkaTextBox.Text = "";
            proizvoditelTextBox.Text = "";
            srok_godnostiTextBox.Text = "";
            cenaTextBox.Text = "";
        }
        private void lekarstvaBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.lekarstvaBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.database2DataSet);

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            Get_List();
            vidimost();
        }

        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "INSERT INTO Lekarstva (Name, Kod, Forma, Dozirovka, Proizvoditel, Srok_godnosti, Cena) " +
                "VALUES (@Name, @Kod, @Forma, @Dozirovka, @Proizvoditel, @Srok_godnosti, @Cena)";
            cmd.Parameters.AddWithValue("@Name", nameTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Kod", kodTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Forma", formaTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Dozirovka", dozirovkaTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Proizvoditel", proizvoditelTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Srok_godnosti", srok_godnostiTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Cena", cenaTextBox.Text.Trim());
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
            if (lekarstvaDataGridView.CurrentRow != null)
            {
                cmd.CommandText = " delete from Lekarstva where id_lekarstva = " + lekarstvaDataGridView[0, lekarstvaDataGridView.CurrentRow.Index].Value.ToString(); ;

                DialogResult rezalt = MessageBox.Show("Удалить препорат? ", "    УДАЛЕНИЕ",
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
            
            if (lekarstvaDataGridView.CurrentRow == null) return;

            int id = Convert.ToInt32(lekarstvaDataGridView.CurrentRow.Cells[0].Value);

            cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "UPDATE Lekarstva SET Name=@Name, Kod=@Kod, Forma=@Forma, " +
                "Dozirovka=@Dozirovka, Proizvoditel=@Proizvoditel, Srok_godnosti=@Srok_godnosti, " +
                "Cena=@Cena WHERE id_lekarstva=@id";

            cmd.Parameters.AddWithValue("@Name", nameTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Kod", kodTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Forma", formaTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Dozirovka", dozirovkaTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Proizvoditel", proizvoditelTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Srok_godnosti", srok_godnostiTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@Cena", cenaTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
            con.Close();

            Get_List();
            vidimost();
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            excelapp = new Excel.Application();
            excelapp.Visible = true;
            excelapp.SheetsInNewWorkbook = 1;
            excelapp.Workbooks.Add(Type.Missing);

            // Заголовок
            excelapp.Cells[1, 1].Value = "Данные по лекарствам";
            excelapp.Cells[1, 1].Font.Size = 14;
            excelapp.Cells[1, 1].Font.Italic = true;
            excelapp.Cells[1, 1].Font.Bold = true;
            excelapp.Cells[1, 1].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

            Excel.Range headerRange = (Excel.Range)excelapp.get_Range("A1", "H1");
            headerRange.Merge(Type.Missing);

            string[] headers = { "Название", "Код", "Форма", "Дозировка", "Производитель", "Срок годности", "Цена" };
            int columnIndex = 1;

            for (int i = 0; i < headers.Length; i++)
            {
                excelapp.Cells[3, columnIndex].Value = headers[i];
                excelapp.Cells[3, columnIndex].Font.Size = 14;
                excelapp.Cells[3, columnIndex].Font.Italic = true;
                excelapp.Cells[3, columnIndex].Font.Bold = true;
                excelapp.Cells[3, columnIndex].Borders.LineStyle = 1;
                excelapp.Cells[3, columnIndex].Borders.Weight = Excel.XlBorderWeight.xlThick;
                excelapp.Columns[columnIndex].ColumnWidth = headers[i].Length + 5;
                columnIndex++;
            }
            string sql = @"
                SELECT
                    [Name],
                    [Kod],
                    [Forma],
                    [Dozirovka],
                    [Proizvoditel],
                    [Srok_godnosti],
                    [Cena]
                FROM
                    Lekarstva";

            string connstring = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Database2.mdf;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connstring))
            {
                conn.Open();
                using (SqlCommand command = new SqlCommand(sql, conn))
                {

                    using (SqlDataReader dr = command.ExecuteReader())
                    {
                        int rowIndex = 4; // начинаем со 4-й строки (после заголовков)
                        while (dr.Read())
                        {
                            excelapp.Cells[rowIndex, 1].Value = dr["Name"].ToString();
                            excelapp.Cells[rowIndex, 2].Value = dr["Kod"].ToString();
                            excelapp.Cells[rowIndex, 3].Value = dr["Forma"].ToString();
                            excelapp.Cells[rowIndex, 4].Value = dr["Dozirovka"].ToString();
                            excelapp.Cells[rowIndex, 5].Value = dr["Proizvoditel"].ToString();

                            // Формат даты
                            DateTime srok;
                            if (DateTime.TryParse(dr["Srok_godnosti"].ToString(), out srok))
                            {
                                excelapp.Cells[rowIndex, 6].Value = srok.ToString("dd.MM.yyyy");
                            }
                            else
                            {
                                excelapp.Cells[rowIndex, 6].Value = dr["Srok_godnosti"].ToString();
                            }
                            decimal price;
                            if (decimal.TryParse(dr["Cena"].ToString(), out price))
                            {
                                excelapp.Cells[rowIndex, 7].Value = price;
                            }
                            else
                            {
                                excelapp.Cells[rowIndex, 7].Value = dr["Cena"].ToString();
                            }

                            rowIndex++;
                        }
                    }
                }
            }
        }
    }
}
