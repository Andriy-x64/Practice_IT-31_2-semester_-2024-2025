using System.Windows.Forms;

namespace WinForms_Calculator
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
        // Створення екземпляр класу калькулятора для обробки логіки
        Calculator calc = new Calculator();

        // Метод для додавання цифри до дисплея
        private void AppendDigitToDisplay(string digit)
        {
            // Якщо очікується нове число, очистити дисплей
            if (calc.IsWaitingForNewInput)
            {
                lblDisplay.Text = "";
                calc.MarkInputStarted();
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
            lblDisplay.Focus(); // Знімаємо фокус, щоб Enter завжди працював як =
        }

        // Метод для обробки вибору математичної операції 
        private void ProcessOperation(char op)
        {
            double currentNumber = TextToNumber(lblDisplay.Text);
            calc.SetOperation(currentNumber, op);
        }
        //===  Обробник подій клавіатури === 
        private void Form_KeyDown(object sender, KeyEventArgs e)
        {
            // Знімаємо фокус з кнопок, щоб Enter не натиснув попередню кнопку
            lblDisplay.Focus();

            // Обробка клавіш від 0 до 9
            if (!e.Shift && e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9)
            {
                string digit = (e.KeyCode - Keys.D0).ToString();
                AppendDigitToDisplay(digit);
                e.Handled = true; 
                e.SuppressKeyPress = true; // Забороняє подальшу реакцію вікна
            }
            // Обробка цифрових клавіш на цифровій клавіатурі
            else if (!e.Shift && e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9)
            {
                string digit = (e.KeyCode - Keys.NumPad0).ToString();
                AppendDigitToDisplay(digit);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            // Обробка Backspace для кнопки видалення
            else if (!e.Shift && e.KeyCode == Keys.Back)
            {
                Delete_Click(this, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            // Дріб (крапка або кома)
            else if (!e.Shift && (e.KeyCode == Keys.Decimal || e.KeyCode == Keys.OemPeriod || e.KeyCode == Keys.Oemcomma))
            {
                AppendDigitToDisplay(".");
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            // Додавання (+ на NumPad або Shift + = на основній)
            else if (e.KeyCode == Keys.Add || (e.KeyCode == Keys.Oemplus && e.Shift))
            {
                ProcessOperation('+');
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            // Дорівнює (Enter або просто = на основній клавіатурі)
            else if (e.KeyCode == Keys.Enter || (e.KeyCode == Keys.Oemplus && !e.Shift))
            {
                btnEqual_Click(null, null);
                e.Handled = true;
                e.SuppressKeyPress = true; 
            }
            // Віднімання
            else if (!e.Shift && (e.KeyCode == Keys.Subtract || e.KeyCode == Keys.OemMinus))
            {
                ProcessOperation('-');
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            // Множення (NumPad Multiply або Shift + 8)
            else if (e.KeyCode == Keys.Multiply || (e.KeyCode == Keys.D8 && e.Shift))
            {
                ProcessOperation('*');
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            // Ділення
            else if (!e.Shift && (e.KeyCode == Keys.Divide || e.KeyCode == Keys.OemQuestion || e.KeyCode == Keys.Oem2))
            {
                ProcessOperation('/');
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        // Обробник для математичних операцій
        private void buttonFunction_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            ProcessOperation(btn.Text[0]);
            lblDisplay.Focus(); // Знімаємо фокус з кнопки, щоб Enter працював коректно
        }

        // Обробник кнопки "="
        private void btnEqual_Click(object sender, EventArgs e)
        {
            lblDisplay.Focus(); // Знімаємо фокус з кнопки, щоб уникнути повторних натискань
            if (!calc.HasOperand1) return;
            var operand2 = TextToNumber(lblDisplay.Text);

            try
            {
                // Виконуємо обчислення. Калькулятор повертає числовий результат.
                double result = calc.Calculate(operand2);
                lblDisplay.Text = result.ToString();
            }
            catch (DivideByZeroException)
            {
                lblDisplay.Text = "DIV/Zero!";
                calc.Clear(); // Очищаємо стан, бо обчислення обірвалось
            }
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
            using (ConfirmClearForm confirm = new ConfirmClearForm())   // Відкрити як модальне вікно
            {
                DialogResult result = confirm.ShowDialog(); // Співставлення даних

                if (result == DialogResult.Yes)
                {
                    lblDisplay.Text = "0";
                    calc.Clear(); // Очищаємо стан калькулятора
                }
            }
        }

        private void percent_Click(object sender, EventArgs e)
        {
            if (!calc.HasOperand1) return;
            var operand2 = TextToNumber(lblDisplay.Text);

            // Обчислення відсотка через клас Calculator
            double percentResult = calc.CalculatePercent(operand2);
            lblDisplay.Text = percentResult.ToString();
        }
        private double TextToNumber(string text)
        {
            // Уникнення помилки парсингу при діленні на нуль або порожньому екрані
            if (string.IsNullOrWhiteSpace(text) || text == "DIV/Zero!")
            {
                return 0;
            }

            var decimalSeparator = Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            var localizedString = text.Replace(".", decimalSeparator);
            
            // Використовуємо TryParse для безпечного конвертування
            if (double.TryParse(localizedString, out double number))
            {
                return number;
            }
            
            return 0;
        }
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


        ////////////////////////////////////////////////////////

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
                calc.Clear();
            }
        }
        ////// 


    }
}