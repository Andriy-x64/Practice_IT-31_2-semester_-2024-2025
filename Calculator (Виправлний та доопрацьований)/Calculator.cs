using System;

namespace WinForms_Calculator
{
    // Клас калькулятора для обробки математичної логіки.
    public class Calculator
    {
        // Приватні поля (повна інкапсуляція: ми ховаємо внутрішній стан від Form1)
        private double? _operand1; 
        private char _operation;   
        private bool _isWaitingForNewInput; 

        // Властивість тільки для читання (get): щоб Form1 могла лише перевірити стан, але не змінити
        public bool IsWaitingForNewInput 
        { 
            get { return _isWaitingForNewInput; } 
        }

        // Властивість тільки для читання: перевірка чи встановлено перше число
        public bool HasOperand1 
        { 
            get { return _operand1 != null; } 
        }

        // Конструктор
        public Calculator()
        {
            Clear();
        }

        // Замість присвоєння змінним напряму, форма використовує цей метод
        public void SetOperation(double currentOperand, char operationSymbol)
        {
            _operand1 = currentOperand;
            _operation = operationSymbol;
            _isWaitingForNewInput = true; // Після натискання дії (напр., +) очікуємо нове число на дисплеї
        }

        // Метод, який повідомляє калькулятор, що введення нового числа почалось
        public void MarkInputStarted()
        {
            _isWaitingForNewInput = false;
        }

        // Метод для виконання основних обчислень
        public double Calculate(double operand2)
        {
            if (_operand1 == null) return operand2;

            double result = 0.0;

            switch (_operation)
            {
                case '+':
                    result = _operand1.Value + operand2;
                    break;
                case '-':
                    result = _operand1.Value - operand2;
                    break;
                case '*':
                    result = _operand1.Value * operand2;
                    break;
                case '/':
                    // Обробка помилки при діленні на нуль (кидаємо виключення)
                    if (operand2 == 0)
                    {
                        throw new DivideByZeroException("DIV/Zero!");
                    }
                    result = _operand1.Value / operand2;
                    break;
            }

            // Після обчислення калькулятор автоматично буде очікувати нове введення
            _isWaitingForNewInput = true; 

            return result;
        }

        // Метод для обчислення відсотка
        public double CalculatePercent(double operand2)
        {
            if (_operand1 == null) return 0;

            // Рахуємо відсоток від першого числа
            return (_operand1.Value * operand2) / 100;
        }

        // Метод для повного очищення всіх збережених даних (еквівалент кнопки C)
        public void Clear()
        {
            _operand1 = null;
            _operation = '\0';
            _isWaitingForNewInput = false;
        }
    }
}
