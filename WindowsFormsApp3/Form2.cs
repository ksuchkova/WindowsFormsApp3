using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
using System.String;

namespace WindowsFormsApp3
{
    public partial class Form2 : Form
    {
        private DataTable dataTable = new DataTable();
        private OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=|DataDirectory|\Database.mdb;");
        private OleDbDataAdapter adapter;
        private DataView dataView;


        public Form2()
        {
            InitializeComponent();
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                connection.Open();
                adapter = new OleDbDataAdapter("SELECT * FROM BDfl", connection);
                OleDbCommandBuilder builder = new OleDbCommandBuilder(adapter);
                adapter.Fill(dataTable);

                dataView = new DataView(dataTable);
                dataGridView1.DataSource = dataView;
            }
            catch (OleDbException ex)
            {
                MessageBox.Show($"Ошибка при работе с базой данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        /* ЗАКОММЕНТИРОВАНО, т.к. метод button1_Click  полностью пустой
         private void button1_Click(object sender, EventArgs e)
         {

         }
        */

        private void button2_Click(object sender, EventArgs e)
        {
            // Создаем экземпляр Form3
            Form3 form3 = new Form3();

            // Передаем данные из TextBox'ов в Form3
            form3.TextBox1Value = textBox1.Text;
            form3.TextBox2Value = textBox2.Text;
            form3.TextBox3Value = textBox3.Text;

            // Открываем Form3
            form3.Show();
            this.Hide();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Проверяем, выбрана ли строка в DataGridView
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Получаем индекс выбранной строки
                int selectedRowIndex = dataGridView1.SelectedRows[0].Index;

                // Получаем значения из ячеек выбранной строки
                if (dataTable.Columns.Count >= 4)
                {
                    textBox1.Text = dataTable.Rows[selectedRowIndex][1].ToString(); 
                    textBox2.Text = dataTable.Rows[selectedRowIndex][2].ToString();  
                    textBox3.Text = dataTable.Rows[selectedRowIndex][3].ToString();  
                }
                else
                {
                    MessageBox.Show("В таблице недостаточно столбцов или неверные индексы столбцов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите строку в DataGridView.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void ButE(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

