namespace CustomerValidationApp;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void btnSubmit_Click(object sender, EventArgs e)
    {
        // Clear previous output
        lblOutput.Text = "";

        // Validate Name - cannot be empty
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("Name is required. Please enter your name.",
                "Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        // Validate Age - must be a valid integer
        if (!int.TryParse(txtAge.Text, out int age))
        {
            MessageBox.Show("Age must be a valid whole number.",
                "Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        // Validate Age - must be between 0 and 120
        if (age < 0 || age > 120)
        {
            MessageBox.Show("Age must be between 0 and 120.",
                "Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        // All validations passed - display success message
        lblOutput.Text = $"Hello {txtName.Text}! Your age is {age}.";
    }
}
