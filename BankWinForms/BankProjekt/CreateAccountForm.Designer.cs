namespace BankProjekt
{
    partial class CreateAccountForm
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
            button1 = new Button();
            firstName = new TextBox();
            lastName = new TextBox();
            pin = new TextBox();
            phone = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            newAccountIdMessage = new Label();
            button2 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(351, 224);
            button1.Name = "button1";
            button1.Size = new Size(100, 30);
            button1.TabIndex = 0;
            button1.Text = "Create account";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // firstName
            // 
            firstName.Location = new Point(351, 94);
            firstName.Name = "firstName";
            firstName.Size = new Size(100, 23);
            firstName.TabIndex = 1;
            // 
            // lastName
            // 
            lastName.Location = new Point(351, 123);
            lastName.Name = "lastName";
            lastName.Size = new Size(100, 23);
            lastName.TabIndex = 2;
            // 
            // pin
            // 
            pin.Location = new Point(351, 152);
            pin.Name = "pin";
            pin.Size = new Size(100, 23);
            pin.TabIndex = 3;
            // 
            // phone
            // 
            phone.Location = new Point(351, 181);
            phone.Name = "phone";
            phone.Size = new Size(100, 23);
            phone.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(271, 94);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 5;
            label1.Text = "First name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(271, 123);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 6;
            label2.Text = "Last name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(271, 152);
            label3.Name = "label3";
            label3.Size = new Size(26, 15);
            label3.TabIndex = 7;
            label3.Text = "PIN";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(271, 181);
            label4.Name = "label4";
            label4.Size = new Size(41, 15);
            label4.TabIndex = 8;
            label4.Text = "Phone";
            // 
            // newAccountIdMessage
            // 
            newAccountIdMessage.AutoSize = true;
            newAccountIdMessage.Location = new Point(351, 272);
            newAccountIdMessage.Name = "newAccountIdMessage";
            newAccountIdMessage.Size = new Size(0, 15);
            newAccountIdMessage.TabIndex = 10;
            // 
            // button2
            // 
            button2.Location = new Point(713, 12);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 11;
            button2.Text = "Back";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // CreateAccountForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(newAccountIdMessage);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(phone);
            Controls.Add(pin);
            Controls.Add(lastName);
            Controls.Add(firstName);
            Controls.Add(button1);
            Name = "CreateAccountForm";
            Text = "CreateAccountForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox firstName;
        private TextBox lastName;
        private TextBox pin;
        private TextBox phone;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label newAccountIdMessage;
        private Button button2;
    }
}