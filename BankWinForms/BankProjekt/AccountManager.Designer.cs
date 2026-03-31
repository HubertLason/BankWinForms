namespace BankProjekt
{
    partial class AccountManager
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            amount = new TextBox();
            button1 = new Button();
            button2 = new Button();
            accountid = new TextBox();
            button3 = new Button();
            label1 = new Label();
            moneyAmountLabel = new Label();
            transactionsDataGridView = new DataGridView();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lastNameLabel = new Label();
            label6 = new Label();
            firstNameLabel = new Label();
            button4 = new Button();
            ((System.ComponentModel.ISupportInitialize)transactionsDataGridView).BeginInit();
            SuspendLayout();
            // 
            // amount
            // 
            amount.Location = new Point(331, 37);
            amount.Name = "amount";
            amount.Size = new Size(89, 23);
            amount.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(331, 115);
            button1.Name = "button1";
            button1.Size = new Size(89, 23);
            button1.TabIndex = 2;
            button1.Text = "Deposit";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(331, 144);
            button2.Name = "button2";
            button2.Size = new Size(89, 23);
            button2.TabIndex = 3;
            button2.Text = "Withdraw";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // accountid
            // 
            accountid.Location = new Point(331, 86);
            accountid.Name = "accountid";
            accountid.Size = new Size(89, 23);
            accountid.TabIndex = 4;
            // 
            // button3
            // 
            button3.Location = new Point(331, 173);
            button3.Name = "button3";
            button3.Size = new Size(89, 23);
            button3.TabIndex = 5;
            button3.Text = "Transfer";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 94);
            label1.Name = "label1";
            label1.Size = new Size(44, 15);
            label1.TabIndex = 6;
            label1.Text = "Money";
            // 
            // moneyAmountLabel
            // 
            moneyAmountLabel.AutoSize = true;
            moneyAmountLabel.Location = new Point(110, 94);
            moneyAmountLabel.Name = "moneyAmountLabel";
            moneyAmountLabel.Size = new Size(13, 15);
            moneyAmountLabel.TabIndex = 7;
            moneyAmountLabel.Text = "0";
            // 
            // transactionsDataGridView
            // 
            transactionsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            transactionsDataGridView.Location = new Point(250, 213);
            transactionsDataGridView.Name = "transactionsDataGridView";
            transactionsDataGridView.Size = new Size(260, 225);
            transactionsDataGridView.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(331, 19);
            label2.Name = "label2";
            label2.Size = new Size(89, 15);
            label2.TabIndex = 9;
            label2.Text = "Money amount";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(298, 68);
            label3.Name = "label3";
            label3.Size = new Size(154, 15);
            label3.TabIndex = 10;
            label3.Text = "Account number to transfer";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(31, 40);
            label4.Name = "label4";
            label4.Size = new Size(62, 15);
            label4.TabIndex = 11;
            label4.Text = "First name";
            // 
            // lastNameLabel
            // 
            lastNameLabel.AutoSize = true;
            lastNameLabel.Location = new Point(110, 68);
            lastNameLabel.Name = "lastNameLabel";
            lastNameLabel.Size = new Size(38, 15);
            lastNameLabel.TabIndex = 12;
            lastNameLabel.Text = "label5";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(32, 68);
            label6.Name = "label6";
            label6.Size = new Size(61, 15);
            label6.TabIndex = 13;
            label6.Text = "Last name";
            // 
            // firstNameLabel
            // 
            firstNameLabel.AutoSize = true;
            firstNameLabel.Location = new Point(110, 40);
            firstNameLabel.Name = "firstNameLabel";
            firstNameLabel.Size = new Size(38, 15);
            firstNameLabel.TabIndex = 14;
            firstNameLabel.Text = "label7";
            // 
            // button4
            // 
            button4.Location = new Point(713, 11);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 15;
            button4.Text = "Logout";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // AccountManager
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button4);
            Controls.Add(firstNameLabel);
            Controls.Add(label6);
            Controls.Add(lastNameLabel);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(transactionsDataGridView);
            Controls.Add(moneyAmountLabel);
            Controls.Add(label1);
            Controls.Add(button3);
            Controls.Add(accountid);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(amount);
            Name = "AccountManager";
            Text = "AccountManager";
            ((System.ComponentModel.ISupportInitialize)transactionsDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox amount;
        private Button button1;
        private Button button2;
        private TextBox accountid;
        private Button button3;
        private Label label1;
        private Label moneyAmountLabel;
        private DataGridView transactionsDataGridView;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lastNameLabel;
        private Label label6;
        private Label firstNameLabel;
        private Button button4;
    }
}