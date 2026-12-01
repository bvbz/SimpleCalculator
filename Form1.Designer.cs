namespace SimpleCalculator
{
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
            lblFirst = new Label();
            txtFirst = new TextBox();
            lblSecond = new Label();
            txtSecond = new TextBox();
            btnAdd = new Button();
            btnSubtract = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // lblFirst
            // 
            lblFirst.AutoSize = true;
            lblFirst.Location = new Point(34, 40);
            lblFirst.Margin = new Padding(5, 0, 5, 0);
            lblFirst.Name = "lblFirst";
            lblFirst.Size = new Size(134, 30);
            lblFirst.TabIndex = 0;
            lblFirst.Text = "First number:";
            // 
            // txtFirst
            // 
            txtFirst.Location = new Point(34, 80);
            txtFirst.Margin = new Padding(5, 6, 5, 6);
            txtFirst.Name = "txtFirst";
            txtFirst.Size = new Size(220, 35);
            txtFirst.TabIndex = 1;
            // 
            // lblSecond
            // 
            lblSecond.AutoSize = true;
            lblSecond.Location = new Point(291, 40);
            lblSecond.Margin = new Padding(5, 0, 5, 0);
            lblSecond.Name = "lblSecond";
            lblSecond.Size = new Size(164, 30);
            lblSecond.TabIndex = 2;
            lblSecond.Text = "Second number:";
            // 
            // txtSecond
            // 
            txtSecond.Location = new Point(291, 80);
            txtSecond.Margin = new Padding(5, 6, 5, 6);
            txtSecond.Name = "txtSecond";
            txtSecond.Size = new Size(220, 35);
            txtSecond.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnAdd.Location = new Point(34, 160);
            btnAdd.Margin = new Padding(5, 6, 5, 6);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(223, 80);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSubtract
            // 
            btnSubtract.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSubtract.Location = new Point(291, 160);
            btnSubtract.Margin = new Padding(5, 6, 5, 6);
            btnSubtract.Name = "btnSubtract";
            btnSubtract.Size = new Size(223, 80);
            btnSubtract.TabIndex = 5;
            btnSubtract.Text = "−";
            btnSubtract.UseVisualStyleBackColor = true;
            btnSubtract.Click += btnSubtract_Click;
            // 
            // lblResult
            // 
            lblResult.Font = new Font("Segoe UI", 11F);
            lblResult.Location = new Point(34, 270);
            lblResult.Margin = new Padding(5, 0, 5, 0);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(480, 90);
            lblResult.TabIndex = 6;
            lblResult.Text = "Result:";
            // 
            // Form1
            // 
            AcceptButton = btnAdd;
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 613);
            Controls.Add(lblFirst);
            Controls.Add(txtFirst);
            Controls.Add(lblSecond);
            Controls.Add(txtSecond);
            Controls.Add(btnAdd);
            Controls.Add(btnSubtract);
            Controls.Add(lblResult);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5, 6, 5, 6);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SimpleCalculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFirst;
        private TextBox txtFirst;
        private Label lblSecond;
        private TextBox txtSecond;
        private Button btnAdd;
        private Button btnSubtract;
        private Label lblResult;
    }
}
