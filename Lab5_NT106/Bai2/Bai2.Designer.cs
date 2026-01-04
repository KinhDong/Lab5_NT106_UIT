namespace Lab5_NT106.Bai2
{
    partial class Bai2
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
            btn_Read = new Button();
            tb_Email = new TextBox();
            label1 = new Label();
            lv_Emails = new ListView();
            Email = new ColumnHeader();
            From = new ColumnHeader();
            Time = new ColumnHeader();
            SuspendLayout();
            // 
            // btn_Read
            // 
            btn_Read.Location = new Point(623, 29);
            btn_Read.Name = "btn_Read";
            btn_Read.Size = new Size(112, 34);
            btn_Read.TabIndex = 0;
            btn_Read.Text = "READ";
            btn_Read.UseVisualStyleBackColor = true;
            btn_Read.Click += btn_Read_Click;
            // 
            // tb_Email
            // 
            tb_Email.Location = new Point(113, 26);
            tb_Email.Name = "tb_Email";
            tb_Email.ReadOnly = true;
            tb_Email.Size = new Size(432, 31);
            tb_Email.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 29);
            label1.Name = "label1";
            label1.Size = new Size(58, 25);
            label1.TabIndex = 2;
            label1.Text = "Email:";
            // 
            // lv_Emails
            // 
            lv_Emails.Columns.AddRange(new ColumnHeader[] { Email, From, Time });
            lv_Emails.FullRowSelect = true;
            lv_Emails.GridLines = true;
            lv_Emails.Location = new Point(28, 95);
            lv_Emails.Name = "lv_Emails";
            lv_Emails.Size = new Size(740, 312);
            lv_Emails.TabIndex = 3;
            lv_Emails.UseCompatibleStateImageBehavior = false;
            lv_Emails.View = View.Details;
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
            // Bai2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lv_Emails);
            Controls.Add(label1);
            Controls.Add(tb_Email);
            Controls.Add(btn_Read);
            Name = "Bai2";
            Text = "Bai2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_Read;
        private TextBox tb_Email;
        private Label label1;
        private ListView lv_Emails;
        private ColumnHeader Email;
        private ColumnHeader From;
        private ColumnHeader Time;
    }
}