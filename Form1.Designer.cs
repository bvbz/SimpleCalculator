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
            btnMultiply = new Button();
            btnDivide = new Button();
            lblResult = new Label();
            SuspendLayout();
            //
            // lblFirst
            //
            lblFirst.AutoSize = true;
            lblFirst.Location = new Point(20, 20);
            lblFirst.Name = "lblFirst";
            lblFirst.Size = new Size(84, 15);
            lblFirst.TabIndex = 0;
            lblFirst.Text = "First number:";
            //
            // txtFirst
            //
            txtFirst.Location = new Point(20, 40);
            txtFirst.Name = "txtFirst";
            txtFirst.Size = new Size(130, 23);
            txtFirst.TabIndex = 1;
            //
            // lblSecond
            //
            lblSecond.AutoSize = true;
            lblSecond.Location = new Point(170, 20);
            lblSecond.Name = "lblSecond";
            lblSecond.Size = new Size(98, 15);
            lblSecond.TabIndex = 2;
            lblSecond.Text = "Second number:";
            //
            // txtSecond
            //
            txtSecond.Location = new Point(170, 40);
            txtSecond.Name = "txtSecond";
            txtSecond.Size = new Size(130, 23);
            txtSecond.TabIndex = 3;
            //
            // btnAdd
            //
            btnAdd.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnAdd.Location = new Point(20, 80);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(64, 40);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            //
            // btnSubtract
            //
            btnSubtract.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSubtract.Location = new Point(92, 80);
            btnSubtract.Name = "btnSubtract";
            btnSubtract.Size = new Size(64, 40);
            btnSubtract.TabIndex = 5;
            btnSubtract.Text = "−";
            btnSubtract.UseVisualStyleBackColor = true;
            btnSubtract.Click += btnSubtract_Click;
            // 
            // btnMultiply
            // 
            btnMultiply.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMultiply.Location = new Point(164, 80);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(64, 40);
            btnMultiply.TabIndex = 6;
            btnMultiply.Text = "×";
            btnMultiply.UseVisualStyleBackColor = true;
            btnMultiply.Click += btnMultiply_Click;
            // 
            // btnDivide
            // 
            btnDivide.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDivide.Location = new Point(236, 80);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(64, 40);
            btnDivide.TabIndex = 7;
            btnDivide.Text = "÷";
            btnDivide.UseVisualStyleBackColor = true;
            btnDivide.Click += btnDivide_Click;
            //
            // lblResult
            //
            lblResult.Font = new Font("Segoe UI", 11F);
            lblResult.Location = new Point(20, 135);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(280, 45);
            lblResult.TabIndex = 8;
            lblResult.Text = "Result:";
            //
            // Form1
            //
            AcceptButton = btnAdd;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 195);
            Controls.Add(lblFirst);
            Controls.Add(txtFirst);
            Controls.Add(lblSecond);
            Controls.Add(txtSecond);
            Controls.Add(btnAdd);
            Controls.Add(btnSubtract);
            Controls.Add(btnMultiply);
            Controls.Add(btnDivide);
            Controls.Add(lblResult);
            FormBorderStyle = FormBorderStyle.FixedSingle;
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
        private Button btnMultiply;
        private Button btnDivide;
        private Label lblResult;
    }
}
