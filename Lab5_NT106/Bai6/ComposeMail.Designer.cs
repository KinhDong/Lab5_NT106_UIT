namespace Lab5_NT106.Bai6
{
    partial class ComposeMail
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
            tb_From = new TextBox();
            tb_To = new TextBox();
            rtb_Body = new RichTextBox();
            lv_Attachments = new ListView();
            btn_Attach = new Button();
            label3 = new Label();
            tb_Subject = new TextBox();
            btn_Send = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 28);
            label1.Name = "label1";
            label1.Size = new Size(58, 25);
            label1.TabIndex = 0;
            label1.Text = "From:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 82);
            label2.Name = "label2";
            label2.Size = new Size(34, 25);
            label2.TabIndex = 1;
            label2.Text = "To:";
            // 
            // tb_From
            // 
            tb_From.Location = new Point(137, 29);
            tb_From.Name = "tb_From";
            tb_From.ReadOnly = true;
            tb_From.Size = new Size(359, 31);
            tb_From.TabIndex = 2;
            // 
            // tb_To
            // 
            tb_To.Location = new Point(137, 79);
            tb_To.Name = "tb_To";
            tb_To.Size = new Size(359, 31);
            tb_To.TabIndex = 3;
            // 
            // rtb_Body
            // 
            rtb_Body.Location = new Point(40, 199);
            rtb_Body.Name = "rtb_Body";
            rtb_Body.Size = new Size(456, 158);
            rtb_Body.TabIndex = 4;
            rtb_Body.Text = "";
            // 
            // lv_Attachments
            // 
            lv_Attachments.Location = new Point(540, 29);
            lv_Attachments.Name = "lv_Attachments";
            lv_Attachments.Size = new Size(235, 272);
            lv_Attachments.TabIndex = 5;
            lv_Attachments.UseCompatibleStateImageBehavior = false;
            lv_Attachments.View = View.Tile;
            // 
            // btn_Attach
            // 
            btn_Attach.Location = new Point(591, 323);
            btn_Attach.Name = "btn_Attach";
            btn_Attach.Size = new Size(142, 34);
            btn_Attach.TabIndex = 6;
            btn_Attach.Text = "Attatch files";
            btn_Attach.UseVisualStyleBackColor = true;
            btn_Attach.Click += btn_Attach_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(39, 139);
            label3.Name = "label3";
            label3.Size = new Size(74, 25);
            label3.TabIndex = 7;
            label3.Text = "Subject:";
            // 
            // tb_Subject
            // 
            tb_Subject.Location = new Point(137, 136);
            tb_Subject.Name = "tb_Subject";
            tb_Subject.Size = new Size(359, 31);
            tb_Subject.TabIndex = 8;
            // 
            // btn_Send
            // 
            btn_Send.Location = new Point(346, 388);
            btn_Send.Name = "btn_Send";
            btn_Send.Size = new Size(112, 34);
            btn_Send.TabIndex = 9;
            btn_Send.Text = "SEND";
            btn_Send.UseVisualStyleBackColor = true;
            btn_Send.Click += btn_Send_Click;
            // 
            // ComposeMail
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_Send);
            Controls.Add(tb_Subject);
            Controls.Add(label3);
            Controls.Add(btn_Attach);
            Controls.Add(lv_Attachments);
            Controls.Add(rtb_Body);
            Controls.Add(tb_To);
            Controls.Add(tb_From);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ComposeMail";
            Text = "ComposeMail";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox tb_From;
        private TextBox tb_To;
        private RichTextBox rtb_Body;
        private ListView lv_Attachments;
        private Button btn_Attach;
        private Label label3;
        private TextBox tb_Subject;
        private Button btn_Send;
    }
}