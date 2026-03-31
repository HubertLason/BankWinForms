namespace BankProjekt
{
    partial class LoginForm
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
            id = new TextBox();
            pin = new TextBox();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            button2 = new Button();
            label3 = new Label();
            SuspendLayout();
            // 
            // id
            // 
            id.Location = new Point(346, 112);
            id.Name = "id";
            id.Size = new Size(100, 23);
            id.TabIndex = 0;
            // 
            // pin
            // 
            pin.Location = new Point(346, 141);
            pin.Name = "pin";
            pin.Size = new Size(100, 23);
            pin.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(356, 186);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(285, 112);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 3;
            label1.Text = "Client ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(285, 149);
            label2.Name = "label2";
            label2.Size = new Size(26, 15);
            label2.TabIndex = 4;
            label2.Text = "PIN";
            // 
            // button2
            // 
            button2.Location = new Point(346, 252);
            button2.Name = "button2";
            button2.Size = new Size(90, 39);
            button2.TabIndex = 5;
            button2.Text = "Create account";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(327, 225);
            label3.Name = "label3";
            label3.Size = new Size(128, 15);
            label3.TabIndex = 6;
            label3.Text = "Dont have an account?";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(button2);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(pin);
            Controls.Add(id);
            Name = "LoginForm";
            Text = "LoginForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox id;
        private TextBox pin;
        private Button button1;
        private Label label1;
        private Label label2;
        private Button button2;
        private Label label3;
    }
}