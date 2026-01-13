namespace Store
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
            lblTitle = new Label();
            groupBox1 = new GroupBox();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            lblPurchaseAmount = new Label();
            txtPurchaseAmount = new TextBox();
            btnCalculate = new Button();
            txtResult = new TextBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F);
            lblTitle.Location = new Point(280, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(80, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Phurinat";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblStatus);
            groupBox1.Controls.Add(cboStatus);
            groupBox1.Controls.Add(lblPurchaseAmount);
            groupBox1.Controls.Add(txtPurchaseAmount);
            groupBox1.Controls.Add(btnCalculate);
            groupBox1.Controls.Add(txtResult);
            groupBox1.Location = new Point(12, 45);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(610, 380);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(20, 30);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(42, 15);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "สถานะ";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.FormattingEnabled = true;
            cboStatus.Items.AddRange(new object[] { "ลูกค้าทั่วไป", "ลูกค้าสมาชิก" });
            cboStatus.Location = new Point(80, 27);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(200, 23);
            cboStatus.TabIndex = 1;
            // 
            // lblPurchaseAmount
            // 
            lblPurchaseAmount.AutoSize = true;
            lblPurchaseAmount.Location = new Point(20, 65);
            lblPurchaseAmount.Name = "lblPurchaseAmount";
            lblPurchaseAmount.Size = new Size(47, 15);
            lblPurchaseAmount.TabIndex = 2;
            lblPurchaseAmount.Text = "ยอดซื้อ";
            // 
            // txtPurchaseAmount
            // 
            txtPurchaseAmount.Location = new Point(80, 62);
            txtPurchaseAmount.Name = "txtPurchaseAmount";
            txtPurchaseAmount.Size = new Size(200, 23);
            txtPurchaseAmount.TabIndex = 3;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(350, 27);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(120, 40);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "คำนวณ";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // txtResult
            // 
            txtResult.Location = new Point(80, 100);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.ReadOnly = true;
            txtResult.ScrollBars = ScrollBars.Vertical;
            txtResult.Size = new Size(390, 260);
            txtResult.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(634, 441);
            Controls.Add(groupBox1);
            Controls.Add(lblTitle);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private GroupBox groupBox1;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Label lblPurchaseAmount;
        private TextBox txtPurchaseAmount;
        private Button btnCalculate;
        private TextBox txtResult;
    }
}
