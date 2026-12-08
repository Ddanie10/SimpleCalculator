namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            string path = System.IO.Path.Combine(
            AppContext.BaseDirectory, "Help.txt");
            if (System.IO.File.Exists(path))
                MessageBox.Show(System.IO.File.ReadAllText(path));
            else
                MessageBox.Show("Help.txt is missing.");
        }

        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            if (ValidateInputs(out decimal num1, out decimal num2))
            {
                decimal result = num1 + num2;
                labelResultValue.Text = result.ToString();
            }
        }

        private void ButtonSubtract_Click(object sender, EventArgs e)
        {
            if (ValidateInputs(out decimal num1, out decimal num2))
            {
                decimal result = num1 - num2;
                labelResultValue.Text = result.ToString();
            }
        }

        private void ButtonMultiply_Click(object sender, EventArgs e)
        {
            if (ValidateInputs(out decimal num1, out decimal num2))
            {
                decimal result = num1 * num2;
                labelResultValue.Text = result.ToString();
            }
        }

        private void ButtonDivide_Click(object sender, EventArgs e)
        {
            if (ValidateInputs(out decimal num1, out decimal num2))
            {
                if (num2 == 0)
                {
                    MessageBox.Show("Cannot divide by zero.", "Math Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal result = num1 / num2;
                labelResultValue.Text = result.ToString();
            }
        }

        private bool ValidateInputs(out decimal num1, out decimal num2)
        {
            num1 = 0;
            num2 = 0;

            if (string.IsNullOrWhiteSpace(textBoxNum1.Text))
            {
                MessageBox.Show("Please enter the first number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxNum1.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxNum2.Text))
            {
                MessageBox.Show("Please enter the second number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxNum2.Focus();
                return false;
            }

            if (!decimal.TryParse(textBoxNum1.Text, out num1))
            {
                MessageBox.Show("First number must be a valid decimal.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxNum1.Focus();
                textBoxNum1.SelectAll();
                return false;
            }

            if (!decimal.TryParse(textBoxNum2.Text, out num2))
            {
                MessageBox.Show("Second number must be a valid decimal.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxNum2.Focus();
                textBoxNum2.SelectAll();
                return false;
            }

            return true;
        }
    }
}
