namespace BankAccount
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
            label1 = new Label();
            label2 = new Label();
            OwnerTxt = new TextBox();
            AmountNum = new NumericUpDown();
            BankAccountsGrid = new DataGridView();
            CreatAccountBtn = new Button();
            DepositBtn = new Button();
            WithdrawBtn = new Button();
            label3 = new Label();
            label4 = new Label();
            InterestRateNum = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)AmountNum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BankAccountsGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)InterestRateNum).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(107, 47);
            label1.Name = "label1";
            label1.Size = new Size(79, 30);
            label1.TabIndex = 0;
            label1.Text = "Owner:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(107, 326);
            label2.Name = "label2";
            label2.Size = new Size(69, 21);
            label2.TabIndex = 1;
            label2.Text = "Amount:";
            // 
            // Ownertxt
            // 
            OwnerTxt.Location = new Point(183, 54);
            OwnerTxt.Name = "Ownertxt";
            OwnerTxt.Size = new Size(231, 23);
            OwnerTxt.TabIndex = 2;
            // 
            // AmountNum
            // 
            AmountNum.Location = new Point(278, 331);
            AmountNum.Maximum = new decimal(new int[] { -559939585, 902409669, 54, 0 });
            AmountNum.Minimum = new decimal(new int[] { -559939585, 902409669, 54, int.MinValue });
            AmountNum.Name = "AmountNum";
            AmountNum.Size = new Size(120, 23);
            AmountNum.TabIndex = 3;
            // 
            // BankAccountsGrid
            // 
            BankAccountsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            BankAccountsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            BankAccountsGrid.Location = new Point(420, 54);
            BankAccountsGrid.Name = "BankAccountsGrid";
            BankAccountsGrid.Size = new Size(421, 274);
            BankAccountsGrid.TabIndex = 4;
            BankAccountsGrid.CellContentClick += BankAccountsGrid_CellContentClick;
            // 
            // CreatAccountBtn
            // 
            CreatAccountBtn.Location = new Point(247, 83);
            CreatAccountBtn.Name = "CreatAccountBtn";
            CreatAccountBtn.Size = new Size(167, 31);
            CreatAccountBtn.TabIndex = 5;
            CreatAccountBtn.Text = "Craete account";
            CreatAccountBtn.UseVisualStyleBackColor = true;
            CreatAccountBtn.Click += CreatAccountBtn_Click;
            // 
            // DepositBtn
            // 
            DepositBtn.Location = new Point(420, 331);
            DepositBtn.Name = "DepositBtn";
            DepositBtn.Size = new Size(205, 23);
            DepositBtn.TabIndex = 6;
            DepositBtn.Text = "Deposit";
            DepositBtn.UseVisualStyleBackColor = true;
            DepositBtn.Click += DepositBtn_Click;
            // 
            // WithdrawBtn
            // 
            WithdrawBtn.Location = new Point(649, 331);
            WithdrawBtn.Name = "WithdrawBtn";
            WithdrawBtn.Size = new Size(192, 23);
            WithdrawBtn.TabIndex = 7;
            WithdrawBtn.Text = "withdraw";
            WithdrawBtn.UseVisualStyleBackColor = true;
            WithdrawBtn.Click += WithdrawBtn_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 8;
            label3.Text = "label3";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(107, 277);
            label4.Name = "label4";
            label4.Size = new Size(124, 21);
            label4.TabIndex = 9;
            label4.Text = "Interest Rate (%)";
            // 
            // InterestRateNum
            // 
            InterestRateNum.Location = new Point(312, 275);
            InterestRateNum.Name = "InterestRateNum";
            InterestRateNum.Size = new Size(86, 23);
            InterestRateNum.TabIndex = 10;
            InterestRateNum.ValueChanged += InterestRateNum_ValueChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1032, 450);
            Controls.Add(InterestRateNum);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(WithdrawBtn);
            Controls.Add(DepositBtn);
            Controls.Add(CreatAccountBtn);
            Controls.Add(BankAccountsGrid);
            Controls.Add(AmountNum);
            Controls.Add(OwnerTxt);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)AmountNum).EndInit();
            ((System.ComponentModel.ISupportInitialize)BankAccountsGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)InterestRateNum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox OwnerTxt;
        private NumericUpDown AmountNum;
        private DataGridView BankAccountsGrid;
        private Button CreatAccountBtn;
        private Button DepositBtn;
        private Button WithdrawBtn;
        private Label label3;
        private Label label4;
        private NumericUpDown InterestRateNum;
    }
}
