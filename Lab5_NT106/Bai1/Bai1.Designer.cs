namespace Lab5_NT106.Bai1
{
    partial class Bai1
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
            btn_Send = new Button();
            lb_From = new Label();
            lb_To = new Label();
            lb_Subject = new Label();
            lb_Body = new Label();
            tb_From = new TextBox();
            tb_Subject = new TextBox();
            tb_To = new TextBox();
            rtb_Body = new RichTextBox();
            SuspendLayout();
            // 
            // btn_Send
            // 
            btn_Send.Location = new Point(38, 30);
            btn_Send.Name = "btn_Send";
            btn_Send.Size = new Size(130, 85);
            btn_Send.TabIndex = 0;
            btn_Send.Text = "SEND";
            btn_Send.UseVisualStyleBackColor = true;
            btn_Send.Click += btn_Send_Click;
            // 
            // lb_From
            // 
            lb_From.AutoSize = true;
            lb_From.Location = new Point(210, 33);
            lb_From.Name = "lb_From";
            lb_From.Size = new Size(58, 25);
            lb_From.TabIndex = 1;
            lb_From.Text = "From:";
            // 
            // lb_To
            // 
            lb_To.AutoSize = true;
            lb_To.Location = new Point(210, 90);
            lb_To.Name = "lb_To";
            lb_To.Size = new Size(34, 25);
            lb_To.TabIndex = 2;
            lb_To.Text = "To:";
            // 
            // lb_Subject
            // 
            lb_Subject.AutoSize = true;
            lb_Subject.Location = new Point(38, 145);
            lb_Subject.Name = "lb_Subject";
            lb_Subject.Size = new Size(74, 25);
            lb_Subject.TabIndex = 3;
            lb_Subject.Text = "Subject:";
            // 
            // lb_Body
            // 
            lb_Body.AutoSize = true;
            lb_Body.Location = new Point(38, 208);
            lb_Body.Name = "lb_Body";
            lb_Body.Size = new Size(57, 25);
            lb_Body.TabIndex = 4;
            lb_Body.Text = "Body:";
            // 
            // tb_From
            // 
            tb_From.Location = new Point(292, 30);
            tb_From.Name = "tb_From";
            tb_From.ReadOnly = true;
            tb_From.Size = new Size(484, 31);
            tb_From.TabIndex = 5;
            // 
            // tb_Subject
            // 
            tb_Subject.Location = new Point(143, 142);
            tb_Subject.Name = "tb_Subject";
            tb_Subject.Size = new Size(633, 31);
            tb_Subject.TabIndex = 6;
            // 
            // tb_To
            // 
            tb_To.Location = new Point(292, 87);
            tb_To.Name = "tb_To";
            tb_To.Size = new Size(484, 31);
            tb_To.TabIndex = 7;
            // 
            // rtb_Body
            // 
            rtb_Body.Location = new Point(143, 208);
            rtb_Body.Name = "rtb_Body";
            rtb_Body.Size = new Size(633, 214);
            rtb_Body.TabIndex = 8;
            rtb_Body.Text = "";
            // 
            // Bai1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(rtb_Body);
            Controls.Add(tb_To);
            Controls.Add(tb_Subject);
            Controls.Add(tb_From);
            Controls.Add(lb_Body);
            Controls.Add(lb_Subject);
            Controls.Add(lb_To);
            Controls.Add(lb_From);
            Controls.Add(btn_Send);
            Name = "Bai1";
            Text = "BuiCongDinh_24520303";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_Send;
        private Label lb_From;
        private Label lb_To;
        private Label lb_Subject;
        private Label lb_Body;
        private TextBox tb_From;
        private TextBox tb_Subject;
        private TextBox tb_To;
        private RichTextBox rtb_Body;
    }
}
