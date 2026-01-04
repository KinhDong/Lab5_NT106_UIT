namespace Lab5_NT106.Bai6
{
    partial class Bai6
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
            tb_Email = new TextBox();
            tb_Password = new TextBox();
            btn_Login = new Button();
            btn_Refresh = new Button();
            btn_Compose = new Button();
            lv_Emails = new ListView();
            Email = new ColumnHeader();
            From = new ColumnHeader();
            Time = new ColumnHeader();
            btn_Logout = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 19);
            label1.Name = "label1";
            label1.Size = new Size(58, 25);
            label1.TabIndex = 0;
            label1.Text = "Email:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 77);
            label2.Name = "label2";
            label2.Size = new Size(91, 25);
            label2.TabIndex = 1;
            label2.Text = "Password:";
            // 
            // tb_Email
            // 
            tb_Email.Location = new Point(143, 19);
            tb_Email.Name = "tb_Email";
            tb_Email.Size = new Size(298, 31);
            tb_Email.TabIndex = 3;
            // 
            // tb_Password
            // 
            tb_Password.Location = new Point(143, 74);
            tb_Password.Name = "tb_Password";
            tb_Password.PasswordChar = '*';
            tb_Password.Size = new Size(298, 31);
            tb_Password.TabIndex = 4;
            // 
            // btn_Login
            // 
            btn_Login.Location = new Point(504, 17);
            btn_Login.Name = "btn_Login";
            btn_Login.Size = new Size(112, 34);
            btn_Login.TabIndex = 6;
            btn_Login.Text = "Login";
            btn_Login.UseVisualStyleBackColor = true;
            btn_Login.Click += btn_Login_Click;
            // 
            // btn_Refresh
            // 
            btn_Refresh.Enabled = false;
            btn_Refresh.Location = new Point(504, 72);
            btn_Refresh.Name = "btn_Refresh";
            btn_Refresh.Size = new Size(112, 34);
            btn_Refresh.TabIndex = 7;
            btn_Refresh.Text = "Refresh";
            btn_Refresh.UseVisualStyleBackColor = true;
            btn_Refresh.Click += btn_Refresh_Click;
            // 
            // btn_Compose
            // 
            btn_Compose.Enabled = false;
            btn_Compose.Location = new Point(657, 71);
            btn_Compose.Name = "btn_Compose";
            btn_Compose.Size = new Size(112, 34);
            btn_Compose.TabIndex = 8;
            btn_Compose.Text = "Compose";
            btn_Compose.UseVisualStyleBackColor = true;
            btn_Compose.Click += btn_Compose_Click;
            // 
            // lv_Emails
            // 
            lv_Emails.Columns.AddRange(new ColumnHeader[] { Email, From, Time });
            lv_Emails.FullRowSelect = true;
            lv_Emails.GridLines = true;
            lv_Emails.Location = new Point(29, 135);
            lv_Emails.Name = "lv_Emails";
            lv_Emails.Size = new Size(740, 312);
            lv_Emails.TabIndex = 9;
            lv_Emails.UseCompatibleStateImageBehavior = false;
            lv_Emails.View = View.Details;
            lv_Emails.SelectedIndexChanged += lv_Emails_SelectedIndexChanged;
            // 
            // Email
            // 
            Email.Text = "Email";
            Email.Width = 240;
            // 
            // From
            // 
            From.Text = "From";
            From.Width = 240;
            // 
            // Time
            // 
            Time.Text = "Time";
            Time.Width = 260;
            // 
            // btn_Logout
            // 
            btn_Logout.Enabled = false;
            btn_Logout.Location = new Point(657, 17);
            btn_Logout.Name = "btn_Logout";
            btn_Logout.Size = new Size(112, 34);
            btn_Logout.TabIndex = 10;
            btn_Logout.Text = "Logout";
            btn_Logout.UseVisualStyleBackColor = true;
            btn_Logout.Click += btn_Logout_Click;
            // 
            // Bai6
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 468);
            Controls.Add(btn_Logout);
            Controls.Add(lv_Emails);
            Controls.Add(btn_Compose);
            Controls.Add(btn_Refresh);
            Controls.Add(btn_Login);
            Controls.Add(tb_Password);
            Controls.Add(tb_Email);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Bai6";
            Text = "Bai6";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox tb_Email;
        private TextBox tb_Password;
        private TextBox textBox3;
        private Button btn_Login;
        private Button btn_Refresh;
        private Button btn_Compose;
        private ListView lv_Emails;
        private ColumnHeader Email;
        private ColumnHeader From;
        private ColumnHeader Time;
        private Button btn_Logout;
    }
}