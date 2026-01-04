namespace Lab5_NT106
{
    partial class AppPassword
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
            label1 = new Label();
            label2 = new Label();
            tb_Confirm = new Button();
            tb_Email = new TextBox();
            tb_Password = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(66, 37);
            label1.Name = "label1";
            label1.Size = new Size(58, 25);
            label1.TabIndex = 0;
            label1.Text = "Email:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(66, 105);
            label2.Name = "label2";
            label2.Size = new Size(122, 25);
            label2.TabIndex = 1;
            label2.Text = "App Pasword:";
            // 
            // tb_Confirm
            // 
            tb_Confirm.Location = new Point(272, 182);
            tb_Confirm.Name = "tb_Confirm";
            tb_Confirm.Size = new Size(112, 34);
            tb_Confirm.TabIndex = 2;
            tb_Confirm.Text = "Xác nhận";
            tb_Confirm.UseVisualStyleBackColor = true;
            tb_Confirm.Click += tb_Confirm_Click;
            // 
            // tb_Email
            // 
            tb_Email.Location = new Point(244, 34);
            tb_Email.Name = "tb_Email";
            tb_Email.Size = new Size(359, 31);
            tb_Email.TabIndex = 3;
            // 
            // tb_Password
            // 
            tb_Password.Location = new Point(244, 102);
            tb_Password.Name = "tb_Password";
            tb_Password.Size = new Size(359, 31);
            tb_Password.TabIndex = 4;
            // 
            // AppPassword
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(650, 255);
            Controls.Add(tb_Password);
            Controls.Add(tb_Email);
            Controls.Add(tb_Confirm);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AppPassword";
            Text = "AppPassword";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button tb_Confirm;
        private TextBox tb_Email;
        private TextBox tb_Password;
    }
}