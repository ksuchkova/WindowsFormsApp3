using System;
using System.Windows.Forms;
using System.String;

namespace WindowsFormsApp3
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        // Public properties для TextBox'ов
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
        public string ComboBox1Value
        {
            get { return comboBox1.Text; }
            set { comboBox1.Text = value; }
        }
        public string ComboBox2Value
        {
            get { return comboBox2.Text; }
            set { comboBox2.Text = value; }
        }
        public string ComboBox3Value
        {
            get { return comboBox3.Text; }
            set { comboBox3.Text = value; }
        }

        // Public property для DateTimePicker
        public DateTime DateTimePicker1Value
        {
            get { return dateTimePicker1.Value; }
            set { dateTimePicker1.Value = value; }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Создаем экземпляр Form1
            Form1 form1 = new Form1();

            // Копируем данные из TextBox'ов Form3 в TextBox'ы Form1 через public properties
            form1.TextBox1Value = TextBox1Value;
            form1.TextBox2Value = TextBox2Value;
            form1.TextBox3Value = TextBox3Value;
            form1.TextBox4Value = TextBox4Value;
            form1.TextBox5Value = TextBox5Value;
            form1.TextBox6Value = TextBox6Value;
            form1.TextBox7Value = TextBox7Value;

            // Копируем данные из ComboBox'ов Form3 в TextBox'ы Form1 через public properties
            form1.TextBox8Value = ComboBox1Value;
            form1.TextBox9Value = ComboBox2Value;
            form1.TextBox10Value = ComboBox3Value;

            // Копируем данные из DateTimePicker Form3 в TextBox Form1 через public property
            form1.TextBox11Value = DateTimePicker1Value.ToShortDateString();

            // Показываем Form1 и скрываем Form3
            form1.Show();
            this.Hide();
        }

        //Удалил все неиспользуемые обработчики событий.
        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void ButE(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
