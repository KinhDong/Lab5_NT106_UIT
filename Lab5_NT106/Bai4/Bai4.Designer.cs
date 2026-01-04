namespace Lab5_NT106.Bai4
{
    partial class Bai4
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
            tb_CustomEmail = new TextBox();
            cb_FilmName = new ComboBox();
            cb_Room = new ComboBox();
            btn_Book = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label5 = new Label();
            panel1 = new Panel();
            btn_B4 = new Button();
            btn_B3 = new Button();
            btn_B2 = new Button();
            btn_C5 = new Button();
            btn_C1 = new Button();
            btn_C4 = new Button();
            btn_C3 = new Button();
            btn_C2 = new Button();
            btn_A5 = new Button();
            btn_A4 = new Button();
            btn_A3 = new Button();
            btn_A2 = new Button();
            btn_A1 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // tb_CustomEmail
            // 
            tb_CustomEmail.Location = new Point(215, 28);
            tb_CustomEmail.Name = "tb_CustomEmail";
            tb_CustomEmail.Size = new Size(342, 31);
            tb_CustomEmail.TabIndex = 0;
            // 
            // cb_FilmName
            // 
            cb_FilmName.FormattingEnabled = true;
            cb_FilmName.Location = new Point(215, 94);
            cb_FilmName.Name = "cb_FilmName";
            cb_FilmName.Size = new Size(342, 33);
            cb_FilmName.TabIndex = 3;
            cb_FilmName.SelectedIndexChanged += cb_FilmName_SelectedIndexChanged;
            // 
            // cb_Room
            // 
            cb_Room.FormattingEnabled = true;
            cb_Room.Location = new Point(215, 163);
            cb_Room.Name = "cb_Room";
            cb_Room.Size = new Size(342, 33);
            cb_Room.TabIndex = 4;
            cb_Room.SelectedIndexChanged += cb_Room_SelectedIndexChanged;
            // 
            // btn_Book
            // 
            btn_Book.Location = new Point(285, 539);
            btn_Book.Name = "btn_Book";
            btn_Book.Size = new Size(112, 34);
            btn_Book.TabIndex = 7;
            btn_Book.Text = "Đặt";
            btn_Book.UseVisualStyleBackColor = true;
            btn_Book.Click += btn_Book_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(60, 31);
            label1.Name = "label1";
            label1.Size = new Size(121, 25);
            label1.TabIndex = 8;
            label1.Text = "Email của bạn";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(60, 97);
            label2.Name = "label2";
            label2.Size = new Size(84, 25);
            label2.TabIndex = 9;
            label2.Text = "Tên phim";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(60, 166);
            label3.Name = "label3";
            label3.Size = new Size(110, 25);
            label3.TabIndex = 10;
            label3.Text = "Phòng chiếu";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(60, 248);
            label5.Name = "label5";
            label5.Size = new Size(85, 25);
            label5.TabIndex = 12;
            label5.Text = "Chỗ ngồi";
            // 
            // panel1
            // 
            panel1.Controls.Add(btn_B4);
            panel1.Controls.Add(btn_B3);
            panel1.Controls.Add(btn_B2);
            panel1.Controls.Add(btn_C5);
            panel1.Controls.Add(btn_C1);
            panel1.Controls.Add(btn_C4);
            panel1.Controls.Add(btn_C3);
            panel1.Controls.Add(btn_C2);
            panel1.Controls.Add(btn_A5);
            panel1.Controls.Add(btn_A4);
            panel1.Controls.Add(btn_A3);
            panel1.Controls.Add(btn_A2);
            panel1.Controls.Add(btn_A1);
            panel1.Location = new Point(172, 248);
            panel1.Name = "panel1";
            panel1.Size = new Size(470, 242);
            panel1.TabIndex = 14;
            // 
            // btn_B4
            // 
            btn_B4.Enabled = false;
            btn_B4.Location = new Point(299, 22);
            btn_B4.Name = "btn_B4";
            btn_B4.Size = new Size(49, 34);
            btn_B4.TabIndex = 12;
            btn_B4.Text = "B4";
            btn_B4.UseVisualStyleBackColor = true;
            // 
            // btn_B3
            // 
            btn_B3.Enabled = false;
            btn_B3.Location = new Point(216, 22);
            btn_B3.Name = "btn_B3";
            btn_B3.Size = new Size(49, 34);
            btn_B3.TabIndex = 11;
            btn_B3.Text = "B3";
            btn_B3.UseVisualStyleBackColor = true;
            // 
            // btn_B2
            // 
            btn_B2.Enabled = false;
            btn_B2.Location = new Point(137, 22);
            btn_B2.Name = "btn_B2";
            btn_B2.Size = new Size(49, 34);
            btn_B2.TabIndex = 10;
            btn_B2.Text = "B2";
            btn_B2.UseVisualStyleBackColor = true;
            // 
            // btn_C5
            // 
            btn_C5.Enabled = false;
            btn_C5.Location = new Point(336, 188);
            btn_C5.Name = "btn_C5";
            btn_C5.Size = new Size(49, 34);
            btn_C5.TabIndex = 9;
            btn_C5.Text = "C5";
            btn_C5.UseVisualStyleBackColor = true;
            // 
            // btn_C1
            // 
            btn_C1.Enabled = false;
            btn_C1.Location = new Point(256, 188);
            btn_C1.Name = "btn_C1";
            btn_C1.Size = new Size(49, 34);
            btn_C1.TabIndex = 8;
            btn_C1.Text = "C1";
            btn_C1.UseVisualStyleBackColor = true;
            // 
            // btn_C4
            // 
            btn_C4.Enabled = false;
            btn_C4.Location = new Point(408, 104);
            btn_C4.Name = "btn_C4";
            btn_C4.Size = new Size(49, 34);
            btn_C4.TabIndex = 7;
            btn_C4.Text = "C4";
            btn_C4.UseVisualStyleBackColor = true;
            // 
            // btn_C3
            // 
            btn_C3.Enabled = false;
            btn_C3.Location = new Point(336, 104);
            btn_C3.Name = "btn_C3";
            btn_C3.Size = new Size(49, 34);
            btn_C3.TabIndex = 6;
            btn_C3.Text = "C3";
            btn_C3.UseVisualStyleBackColor = true;
            // 
            // btn_C2
            // 
            btn_C2.Enabled = false;
            btn_C2.Location = new Point(256, 104);
            btn_C2.Name = "btn_C2";
            btn_C2.Size = new Size(49, 34);
            btn_C2.TabIndex = 5;
            btn_C2.Text = "C2";
            btn_C2.UseVisualStyleBackColor = true;
            // 
            // btn_A5
            // 
            btn_A5.Enabled = false;
            btn_A5.Location = new Point(176, 188);
            btn_A5.Name = "btn_A5";
            btn_A5.Size = new Size(49, 34);
            btn_A5.TabIndex = 4;
            btn_A5.Text = "A5";
            btn_A5.UseVisualStyleBackColor = true;
            // 
            // btn_A4
            // 
            btn_A4.Enabled = false;
            btn_A4.Location = new Point(176, 104);
            btn_A4.Name = "btn_A4";
            btn_A4.Size = new Size(49, 34);
            btn_A4.TabIndex = 3;
            btn_A4.Text = "A4";
            btn_A4.UseVisualStyleBackColor = true;
            // 
            // btn_A3
            // 
            btn_A3.Enabled = false;
            btn_A3.Location = new Point(94, 104);
            btn_A3.Name = "btn_A3";
            btn_A3.Size = new Size(49, 34);
            btn_A3.TabIndex = 2;
            btn_A3.Text = "A3";
            btn_A3.UseVisualStyleBackColor = true;
            // 
            // btn_A2
            // 
            btn_A2.Enabled = false;
            btn_A2.Location = new Point(13, 104);
            btn_A2.Name = "btn_A2";
            btn_A2.Size = new Size(49, 34);
            btn_A2.TabIndex = 1;
            btn_A2.Text = "A2";
            btn_A2.UseVisualStyleBackColor = true;
            // 
            // btn_A1
            // 
            btn_A1.Enabled = false;
            btn_A1.Location = new Point(94, 188);
            btn_A1.Name = "btn_A1";
            btn_A1.Size = new Size(49, 34);
            btn_A1.TabIndex = 0;
            btn_A1.Text = "A1";
            btn_A1.UseVisualStyleBackColor = true;
            // 
            // Bai4
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(671, 623);
            Controls.Add(panel1);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btn_Book);
            Controls.Add(cb_Room);
            Controls.Add(cb_FilmName);
            Controls.Add(tb_CustomEmail);
            Name = "Bai4";
            Text = "Bai4";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tb_CustomEmail;
        private ComboBox cb_FilmName;
        private ComboBox cb_Room;
        private Button btn_Book;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label5;
        private Panel panel1;
        private Button btn_A2;
        private Button btn_A1;
        private Button btn_B3;
        private Button btn_B2;
        private Button btn_C5;
        private Button btn_C1;
        private Button btn_C4;
        private Button btn_C3;
        private Button btn_C2;
        private Button btn_A5;
        private Button btn_A4;
        private Button btn_A3;
        private Button btn_B4;
    }
}