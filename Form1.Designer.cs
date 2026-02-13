namespace CustomerValidationApp;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lblNamePrompt = new Label();
        txtName = new TextBox();
        lblAgePrompt = new Label();
        txtAge = new TextBox();
        btnSubmit = new Button();
        lblOutput = new Label();
        SuspendLayout();
        //
        // lblNamePrompt
        //
        lblNamePrompt.AutoSize = true;
        lblNamePrompt.Location = new Point(30, 30);
        lblNamePrompt.Name = "lblNamePrompt";
        lblNamePrompt.Size = new Size(50, 20);
        lblNamePrompt.TabIndex = 0;
        lblNamePrompt.Text = "Name:";
        //
        // txtName
        //
        txtName.Location = new Point(120, 27);
        txtName.Name = "txtName";
        txtName.Size = new Size(250, 27);
        txtName.TabIndex = 1;
        //
        // lblAgePrompt
        //
        lblAgePrompt.AutoSize = true;
        lblAgePrompt.Location = new Point(30, 75);
        lblAgePrompt.Name = "lblAgePrompt";
        lblAgePrompt.Size = new Size(39, 20);
        lblAgePrompt.TabIndex = 2;
        lblAgePrompt.Text = "Age:";
        //
        // txtAge
        //
        txtAge.Location = new Point(120, 72);
        txtAge.Name = "txtAge";
        txtAge.Size = new Size(250, 27);
        txtAge.TabIndex = 3;
        //
        // btnSubmit
        //
        btnSubmit.Location = new Point(120, 120);
        btnSubmit.Name = "btnSubmit";
        btnSubmit.Size = new Size(100, 35);
        btnSubmit.TabIndex = 4;
        btnSubmit.Text = "Submit";
        btnSubmit.UseVisualStyleBackColor = true;
        btnSubmit.Click += btnSubmit_Click;
        //
        // lblOutput
        //
        lblOutput.AutoSize = true;
        lblOutput.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblOutput.ForeColor = Color.Green;
        lblOutput.Location = new Point(30, 180);
        lblOutput.Name = "lblOutput";
        lblOutput.Size = new Size(0, 28);
        lblOutput.TabIndex = 5;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(450, 280);
        Controls.Add(lblOutput);
        Controls.Add(btnSubmit);
        Controls.Add(txtAge);
        Controls.Add(lblAgePrompt);
        Controls.Add(txtName);
        Controls.Add(lblNamePrompt);
        Name = "Form1";
        Text = "Customer Validation App";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblNamePrompt;
    private TextBox txtName;
    private Label lblAgePrompt;
    private TextBox txtAge;
    private Button btnSubmit;
    private Label lblOutput;
}
