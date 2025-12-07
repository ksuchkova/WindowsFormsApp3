using System;
using System.Data.OleDb;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.String;
namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        private OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=|DataDirectory|\Database.mdb;");

        // Объявления для TextBox'ов.  ***УБЕДИТЕСЬ, ЧТО ОНИ СОВПАДАЮТ С ИМЕНАМИ В ДИЗАЙНЕРЕ!***
        // Убрал public, т.к. они доступны в Form1.Designer.cs при правильной настройке в дизайнере
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private TextBox textBox7;
        private TextBox textBox8;
        private TextBox textBox9;
        private TextBox textBox10;
        private TextBox textBox11;

        public Form1()
        {
            InitializeComponent();
        }
        public string TextBox1Value
        {
            get { return textBox1.Text; }
            set { textBox1.Text = value; }
        }
        public string TextBox2Value
        {
            get { return textBox2.Text; }
            set { textBox2.Text = value; }
        }
        public string TextBox3Value
        {
            get { return textBox3.Text; }
            set { textBox3.Text = value; }
        }
        public string TextBox4Value
        {
            get { return textBox4.Text; }
            set { textBox4.Text = value; }
        }
        public string TextBox5Value
        {
            get { return textBox5.Text; }
            set { textBox5.Text = value; }
        }
        public string TextBox6Value
        {
            get { return textBox6.Text; }
            set { textBox6.Text = value; }
        }
        public string TextBox7Value
        {
            get { return textBox7.Text; }
            set { textBox7.Text = value; }
        }

        // Public properties для ComboBox'ов
        public string TextBox8Value
        {
            get { return textBox8.Text; }
            set { textBox8.Text = value; }
        }
        public string TextBox9Value
        {
            get { return textBox9.Text; }
            set { textBox9.Text = value; }
        }
        public string TextBox10Value
        {
            get { return textBox10.Text; }
            set { textBox10.Text = value; }
        }

        // Public property для DateTimePicker
        public string TextBox11Value
        {
            get { return textBox11.Text; }
            set { textBox11.Text = value; }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Здесь можно добавить код, который должен выполниться при загрузке формы.
            // Например, загрузка данных из базы, инициализация контролов и т.д.
            //  Пример:
            //  textBox1 = new TextBox();
            //  textBox1.Location = new Point(10, 10); // Пример координат
            //  Controls.Add(textBox1);
        }



        private void button1_Click(object sender, EventArgs e)
        {
            // Проверка, что все TextBox'ы существуют
            // Более лаконичная проверка с использованием массива.  Предполагается, что имена контролов названы логично.
            TextBox[] textBoxes = { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6, textBox7, textBox8, textBox9, textBox10, textBox11 };
            foreach (TextBox textBox in textBoxes)
            {
                if (textBox == null)
                {
                    MessageBox.Show("Один или несколько TextBox'ов не инициализированы. Проверьте имена TextBox'ов в дизайнере и убедитесь, что они правильно связаны с кодом.");
                    return;
                }
            }

            // Проверка на заполненность TextBox'ов
            foreach (TextBox textBox in textBoxes)
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    MessageBox.Show("Пожалуйста, заполните все поля.");
                    return; // Прерываем выполнение, если хотя бы одно поле не заполнено
                }
            }

            // Добавляем проверки для телефонов и даты ДО отправки в базу данных
            if (!IsValidRussianPhoneNumber(textBox6.Text))
            {
                MessageBox.Show("Пожалуйста, введите корректный номер телефона (TextBox6).");
                return;
            }

            if (!IsValidRussianPhoneNumber(textBox7.Text))
            {
                MessageBox.Show("Пожалуйста, введите корректный номер телефона (TextBox7).");
                return;
            }

            if (!IsValidDate(textBox11.Text))
            {
                MessageBox.Show("Пожалуйста, введите дату в правильном формате (TextBox11) в пределах допустимого диапазона.");
                return;
            }

            try
            {
                connection.Open(); 
                string query = "INSERT INTO zakaz (Col1, Col2, Col3, Col4, Col5, Col6, Col7, Col8, Col9, Col10, Col11, Col12, Col13, Col14, ) " +
                               "VALUES (@Value1, @Value2, @Value3, @Value4, @Value5, @Value6, @Value7, @Value8, @Value9, @Value10, @Value11, 0, 0, 0)";


                using (OleDbCommand command = new OleDbCommand(query, connection))
                {


                    command.Parameters.AddWithValue("@Value1", textBox1.Text.Trim());
                    command.Parameters.AddWithValue("@Value2", textBox2.Text.Trim());
                    command.Parameters.AddWithValue("@Value3", textBox3.Text.Trim());
                    command.Parameters.AddWithValue("@Value4", textBox4.Text.Trim());
                    command.Parameters.AddWithValue("@Value5", textBox5.Text.Trim());
                    command.Parameters.AddWithValue("@Value6", textBox6.Text.Trim());
                    command.Parameters.AddWithValue("@Value7", textBox7.Text.Trim());
                    command.Parameters.AddWithValue("@Value8", textBox8.Text.Trim());
                    command.Parameters.AddWithValue("@Value9", textBox9.Text.Trim());
                    command.Parameters.AddWithValue("@Value10", textBox10.Text.Trim());
                    command.Parameters.AddWithValue("@Value11", textBox1.Text.Trim());


                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show($"Данные успешно добавлены в базу данных. Оплатите {textBox2.Text}  с номера телефона {textBox6.Text}");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось добавить данные в базу данных.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при работе с базой данных: " + ex.Message);
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open) // Проверяем, открыто ли соединение
                {
                    connection.Close(); // Закрываем соединение в блоке finally
                }
            }
        }

        // (Опционально) Добавьте код для обработки событий TextChanged для TextBox'ов,
        // если вам нужно выполнять какие-то действия при изменении текста.
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Например, валидация ввода.
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            // Другой код...
        }

        // И так далее для остальных TextBox'ов.

        // Пример:  Если вам нужно что-то сделать при закрытии формы
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Например, сохранение изменений в базе данных.
        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void ButE(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private bool IsValidRussianPhoneNumber(string phoneNumber)
        {
            string pattern = @"^\+79\d{9}$";
            Regex regex = new Regex(pattern);
            return regex.IsMatch(phoneNumber);
        }

        private bool IsValidDate(string dateText)
        {
            if (DateTime.TryParse(dateText, out DateTime date))
            {
                DateTime today = DateTime.Today;
                DateTime oneYearFromNow = today.AddYears(1);

                return date >= today && date <= oneYearFromNow;
            }
            return false;  
        }
    }
}
