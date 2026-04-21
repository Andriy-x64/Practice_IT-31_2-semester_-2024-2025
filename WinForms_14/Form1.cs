namespace WinForms_11_12_13
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string input = string.Empty;       // Рядок для зберігання вводу користувача
        string operand1 = string.Empty;    // Рядок для зберігання першого операнда
        string operand2 = string.Empty;    // Рядок для зберігання другого операнда
        char operation;                    // Символ для операції
        double result = 0.0;               // Розрахований результат
        bool isSecondOperand = false;

        // Обробник для цифрових кнопок і крапки
        private void numberButton_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;

            // Якщо очікується друге число, очистити дисплей
            if (lblDisplay.Text == "0" || isSecondOperand)
            {
                lblDisplay.Text = "";
                isSecondOperand = false;
            }

            // Уникнути повторної крапки
            if (btn.Text == "." && lblDisplay.Text.Contains("."))
                return;

            lblDisplay.Text += btn.Text;
        }

        // Обробник для математичних операцій
        private void buttonFunction_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;

            operand1 = lblDisplay.Text;
            operation = btn.Text[0]; // +, -, *, /
            isSecondOperand = true;
        }

        // Обробник кнопки "="
        private void btnEqual_Click(object sender, EventArgs e)
        {
            operand2 = lblDisplay.Text;

            double num1, num2;
            if (!double.TryParse(operand1, out num1) || !double.TryParse(operand2, out num2))
            {
                lblDisplay.Text = "Помилка";
                return;
            }

            switch (operation)
            {
                case '+':
                    result = num1 + num2;
                    break;
                case '-':
                    result = num1 - num2;
                    break;
                case '*':
                    result = num1 * num2;
                    break;
                case '/':
                    if (num2 == 0)
                    {
                        lblDisplay.Text = "DIV/Zero!";
                        return;
                    }
                    result = num1 / num2;
                    break;
            }

            lblDisplay.Text = result.ToString();
            operand1 = result.ToString(); // для наступних обчислень
            isSecondOperand = true;
        }

        // Видалення останнього символу
        private void Delete_Click(object sender, EventArgs e)
        {
            if (lblDisplay.Text.Length > 1)
            {
                lblDisplay.Text = lblDisplay.Text.Substring(0, lblDisplay.Text.Length - 1);
            }
            else
            {
                lblDisplay.Text = "0";
            }
        }

        // Повне очищення
        private void ClearEntry_Click(object sender, EventArgs e)
        {
            lblDisplay.Text = "0";
            operand1 = operand2 = string.Empty;
            result = 0;
            isSecondOperand = false;
        }

        private void percent_Click(object sender, EventArgs e)
        {
            double num1, num2;
            if (!double.TryParse(operand1, out num1) || !double.TryParse(lblDisplay.Text, out num2))
            {
                lblDisplay.Text = "Помилка";
                return;
            }

            // Обчислення відсотка від першого числа
            num2 = (num1 * num2) / 100;
            lblDisplay.Text = num2.ToString();
        }
    }
}