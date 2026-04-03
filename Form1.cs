using System;
using System.Windows.Forms;

namespace calc
{
    public partial class Form1 : Form
    {
        char operation = ' ';
        bool Dot = true, Eaqually = true, wasOperation = true;
        double firstNum, secNum, result;
        int countOperations=0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Nums(object sender, EventArgs e)
        {
            // Если была операция или равно, начинаем ввод нового числа
            if ((wasOperation) && (Eaqually))
            {
                textBox1.Text += (sender as Button).Text;
            }
            else
            {
                textBox1.Clear();
                textBox1.Text += (sender as Button).Text;
                wasOperation = true;
                Dot = true;
                Eaqually = true;
            }
        }

        private void Clear(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            Dot = true; Eaqually = true; wasOperation = true;
            firstNum = 0;
            secNum = 0;
            countOperations = 0;
        }

        private void SetOperation(char op)
        {
            if (countOperations>0)
            {
                secNum = Convert.ToDouble(textBox1.Text);
                calculate();
                firstNum = result;
            }
                

            if (double.TryParse(textBox1.Text, out firstNum))
            {
                operation = op;
                textBox2.Text = operation.ToString(); // Отображаем операцию
                wasOperation = false;
                Dot = true; // Сбрасываем возможность ввода точки
                countOperations++;
            }
            else
            {
                MessageBox.Show("Введите число перед операцией.");
            }

        }

        private void plus(object sender, EventArgs e) => SetOperation('+');
        private void minus(object sender, EventArgs e) => SetOperation('-');
        private void multiply(object sender, EventArgs e) => SetOperation('*');
        private void device(object sender, EventArgs e) => SetOperation('/');

        private void dot(object sender, EventArgs e)
        {
            if (Dot)
            {
                textBox1.Text += (sender as Button).Text;
                Dot = false;
            }
        }
        private void calculate()
        {
            switch (operation)
            {
                case '+':
                    result = firstNum + secNum;
                    break;
                case '-':
                    result = firstNum - secNum;
                    break;
                case '*':
                    result = firstNum * secNum;
                    break;
                case '/':
                    if (secNum == 0)
                    {
                        textBox1.Text = "Невозможно";
                        return;
                    }
                    result = firstNum / secNum;
                    break;
                default:
                    MessageBox.Show("Выберите операцию.");
                    return;
            }
            textBox1.Text = Convert.ToString(result);
        }
        private void eaqually(object sender, EventArgs e)
        {
            if (double.TryParse(textBox1.Text, out secNum))
            {
                Eaqually = false;
                wasOperation = true;
                calculate();
                countOperations = 0;
                operation = ' '; // Сброс операции после вычисления
                Dot = true; // Разрешаем ввод точки снова
            }
            else
            {
                MessageBox.Show("Введите число для вычисления.");
            }
            
        }
    }
}

