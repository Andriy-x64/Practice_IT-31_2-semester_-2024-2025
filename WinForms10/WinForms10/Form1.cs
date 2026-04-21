namespace WinForms10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonGreet_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text.Trim(); // Отримання тексту з TextBox

            if (!string.IsNullOrEmpty(name))
            {
                MessageBox.Show($"Привіт, {name}!", "Привітання");
            }
            else
            {
                MessageBox.Show("Будь ласка, введіть своє ім’я.", "Помилка");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Можна додати логіку при завантаженні форми, якщо потрібно
        }
    }
}
