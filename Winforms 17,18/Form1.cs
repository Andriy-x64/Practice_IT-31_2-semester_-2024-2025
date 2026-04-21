using System.Windows.Forms;

namespace WinForms_17_18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true; // Увімкнення перехоплення клавіш формою
            this.KeyDown += Form_KeyDown; // Додаємо обробник клавіш

            // Початковий стан калькулятора — УВІМКНЕНО
            radBtn_ON.Checked = true;
        }
        string input = string.Empty;       // Рядок для зберігання вводу користувача
        double? operand1 = null;    // Рядок для зберігання першого операнда
        char operation;                    // Символ для операції
        double result = 0.0;               // Розрахований результат
        bool isSecondOperand = false;



        // Новий метод для додавання цифри до дисплея
        private void AppendDigitToDisplay(string digit)
        {
            // Якщо очікується друге число, очистити дисплей
            if (isSecondOperand)
            {
                lblDisplay.Text = "";
                isSecondOperand = false;
            }

            // Якщо на дисплеї "0" і користувач натискає цифру (крім крапки)
            if (lblDisplay.Text == "0" && digit != ".")
            {
                // Заміна нуля на введену цифру
                lblDisplay.Text = digit;
                return;
            }

            // Якщо кнопка - крапка і на дисплеї вже є крапка - ігнорувати
            if (digit == "." && lblDisplay.Text.Contains("."))
                return;

            // Якщо кнопка - крапка і на дисплеї "0" (або порожньо), додати крапку після нуля
            if (digit == "." && (lblDisplay.Text == "0" || lblDisplay.Text == ""))
            {
                lblDisplay.Text = "0.";
                return;
            }

            // Інакше просто додаємо символ на дисплей
            lblDisplay.Text += digit;
        }

        // Обробник для цифрових кнопок і крапки
        private void numberButton_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            var btnText = btn.Text;
            AppendDigitToDisplay(btnText);
        }

        // Додатковий метод для імітації операцій
        private void SimulateOperation(char op)
        {
            Button tempButton = new Button();
            tempButton.Text = op.ToString();
            buttonFunction_Click(tempButton, EventArgs.Empty);
        }
        //===  Оброюник подій клавіатури === 
        private void Form_KeyDown(object sender, KeyEventArgs e)
        {
            // Обробка клавіш від 0 до 9
            if (!e.Shift && e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9)
            {
                // Перетворюємо KeyCode на відповідний символ
                string digit = (e.KeyCode - Keys.D0).ToString();
                AppendDigitToDisplay(digit);
                e.Handled = true; // Позначаємо подію як оброблену, щоб запобігти подальшій обробці

            }
            // Обробка цифрових клавіш на цифровій клавіатурі
            else if (!e.Shift && e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9)
            {
                string digit = (e.KeyCode - Keys.NumPad0).ToString();
                AppendDigitToDisplay(digit);
                e.Handled = true;
            }


            // Додатково: Обробка Backspace для кнопки "Delete" 
            else if (!e.Shift && e.KeyCode == Keys.Back)
            {
                Delete_Click(this, EventArgs.Empty);
                e.Handled = true;
            }
            // Дріб (крапка)
            else if (!e.Shift && (e.KeyCode == Keys.Decimal || (e.KeyCode == Keys.OemPeriod && !e.Shift)))
            {
                AppendDigitToDisplay(".");
                e.Handled = true;
            }
            // Додавання
            else if (!e.Shift && (e.KeyCode == Keys.Add || (e.KeyCode == Keys.Oemplus && e.Shift)))
            {
                SimulateOperation('+');
                e.Handled = true;
            }
            // Віднімання
            else if (!e.Shift && (e.KeyCode == Keys.Subtract || e.KeyCode == Keys.OemMinus))
            {
                SimulateOperation('-');
                e.Handled = true;
            }
            // Множення
            else if (e.KeyCode == Keys.Multiply || (e.KeyCode == Keys.D8 && e.Shift)) // Shift + 8 = *
            {
                SimulateOperation('*');
                e.Handled = true;
            }
            // Ділення
            else if (e.KeyCode == Keys.Divide || e.KeyCode == Keys.OemQuestion)
            {
                SimulateOperation('/');
                e.Handled = true;
            }
            // Enter як "="
            else if (e.KeyCode == Keys.Enter)
            {
                btnEqual_Click(null, null);
                e.Handled = true;
            }

        }

        // Обробник для математичних операцій
        private void buttonFunction_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;

            operand1 = TextToNumber(lblDisplay.Text);
            operation = btn.Text[0]; // +, -, *, /
            isSecondOperand = true;
        }

        // Обробник кнопки "="
        private void btnEqual_Click(object sender, EventArgs e)
        {
            if (operand1 == null) return;
            var operand2 = TextToNumber(lblDisplay.Text);


            switch (operation)
            {
                case '+':
                    result = operand1.Value + operand2;
                    break;
                case '-':
                    result = operand1.Value - operand2;
                    break;
                case '*':
                    result = operand1.Value * operand2;
                    break;
                case '/':
                    if (operand2 == 0)
                    {
                        lblDisplay.Text = "DIV/Zero!";
                        return;
                    }
                    result = operand1.Value / operand2;
                    break;
            }

            lblDisplay.Text = result.ToString();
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



        private void percent_Click(object sender, EventArgs e)
        {
            if (operand1 == null) return;
            var operand2 = TextToNumber(lblDisplay.Text);

            // Обчислення відсотка від першого числа
            var result = (operand1 * operand2) / 100;
            lblDisplay.Text = result.ToString();
        }
        private double TextToNumber(string text)
        {
            var decimalSeparator = Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            bool replaceRequired = decimalSeparator != ".";
            var localizedString = text;

            if (replaceRequired)
            {
                localizedString = localizedString.Replace(".", decimalSeparator);
            }
            return double.Parse(localizedString);

        }



        /////////////////////////////////////////////////////////////////////////////////////////////////  


        private void SetCalculatorButtonsEnabled(bool enabled)
        {
            // Проходимо всі контролери в TableLayoutPanel
            foreach (Control control in tlpButtonsPanel.Controls)
            {
                // Якщо це кнопка — вмикаємо/вимикаємо
                if (control is Button btn)
                {
                    btn.Enabled = enabled;
                }
            }
        }


        /////
        
        //Окремий обробник подій для ON/OFF
        private void OnOff_CheckedChanged(object sender, EventArgs e)
        {
            // Визначаємо радіокнопку, що спричинила подію
            var radio = sender as RadioButton;
            if (radio == null) return;

            // Якщо ON - вмикаємо калькулятор
            if (radio == radBtn_ON && radio.Checked)        
            {
                this.KeyPreview = true;             // Увімкнути обробку клавіатури
                SetCalculatorButtonsEnabled(true);  // Вмикаємо всі кнопки калькулятора, що в TableLayoutPanel
                lblDisplay.Text = "0";              // Показуємо початковий нуль
            }

            // Якщо OFF - вимикаємо калькулятор
            else if (radio == radBtn_OFF && radio.Checked)
            {
                this.KeyPreview = false;                // Вимикаємо обробку 
                SetCalculatorButtonsEnabled(false);     // Вимикаємо всі кнопки калькулятора, окрім ON/OFF
                //Повне очищення та скикидання
                lblDisplay.Text = "0";
                operand1 = null;
                result = 0.0;
                isSecondOperand = false;
            }
        }

        ////// 


        //Метод який змінює колір чисел відповідно до довжини 
        private void lblDisplay_TextChanged(object sender, EventArgs e)
        {
            int textLength = lblDisplay.Text.Length;

            if (textLength >= 0 && textLength <= 3)
            {
                lblDisplay.ForeColor = Color.Black;
            }
            else if (textLength >= 4 && textLength <= 8)
            {
                lblDisplay.ForeColor = Color.Green;
            }
            else // Більше 8 символів
            {
                lblDisplay.ForeColor = Color.Red;
            }


        }

        // Повне очищення
        private void ClearEntry_Click(object sender, EventArgs e)
        {
            using (ConfirmClearForm confirm = new ConfirmClearForm())   // Відкрити як модальне вікно
            {
                DialogResult result = confirm.ShowDialog(); // Співставлення даних

                if (result == DialogResult.Yes)
                {
                    lblDisplay.Text = "0";
                    operand1 = null;
                    result = 0;
                    isSecondOperand = false;
                }
            }
        }

    }
}