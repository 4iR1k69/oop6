using System;
using System.Windows.Forms;

namespace Lab06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonSolve_Click(object sender, EventArgs e)
        {
            try
            {
                double a = double.Parse(textBoxA.Text);
                double b = double.Parse(textBoxB.Text);

                if (a == 0 && b == 0) throw new ArgumentException("Безліч розв'язків");
                if (a == 0) throw new DivideByZeroException("Немає розв'язків");

                MessageBox.Show($"Корінь: {-b / a}", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("FormatException: Введіть числа, а не текст!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show($"ArgumentException: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show($"DivideByZeroException: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Exception: {ex.Message}", "Невідома помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {

                textBoxA.Focus();
            }
        }
    }
}