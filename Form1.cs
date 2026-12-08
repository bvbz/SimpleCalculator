namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            string path = System.IO.Path.Combine(AppContext.BaseDirectory, "Help.txt");
            if (System.IO.File.Exists(path))
                MessageBox.Show(System.IO.File.ReadAllText(path));
            else
                MessageBox.Show("Help.txt is missing.");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Calculate((a, b) => a + b, "+");
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            Calculate((a, b) => a - b, "−");
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            Calculate((a, b) => a * b, "×");
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            Calculate((a, b) => a / b, "÷");
        }

        private void Calculate(Func<double, double, double> operation, string symbol)
        {
            if (string.IsNullOrWhiteSpace(txtFirst.Text) || string.IsNullOrWhiteSpace(txtSecond.Text))
            {
                ShowError("Please enter both numbers.");
                return;
            }

            if (!double.TryParse(txtFirst.Text, out double a) || !double.TryParse(txtSecond.Text, out double b))
            {
                ShowError("Invalid input. Please enter numbers only.");
                return;
            }

            if (symbol == "÷" && b == 0)
            {
                ShowError("Cannot divide by zero. Please enter a different second number.");
                return;
            }

            double result = operation(a, b);
            lblResult.ForeColor = SystemColors.ControlText;
            lblResult.Text = $"Result: {a} {symbol} {b} = {result}";
        }

        private void ShowError(string message)
        {
            lblResult.ForeColor = Color.Firebrick;
            lblResult.Text = message;
        }
    }
}
