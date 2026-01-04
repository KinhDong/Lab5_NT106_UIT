namespace Lab5_NT106.Bai5
{
    partial class Bai5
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
            lv_Emails = new ListView();
            From = new ColumnHeader();
            Time = new ColumnHeader();
            btn_Read = new Button();
            btn_InsertFoods = new Button();
            btn_Random = new Button();
            picB_FoodImage = new PictureBox();
            lb_FoodName = new Label();
            lb_ContributorName = new Label();
            ((System.ComponentModel.ISupportInitialize)picB_FoodImage).BeginInit();
            SuspendLayout();
            // 
            // lv_Emails
            // 
            lv_Emails.Columns.AddRange(new ColumnHeader[] { From, Time });
            lv_Emails.FullRowSelect = true;
            lv_Emails.GridLines = true;
            lv_Emails.Location = new Point(37, 101);
            lv_Emails.Name = "lv_Emails";
            lv_Emails.Size = new Size(723, 374);
            lv_Emails.TabIndex = 4;
            lv_Emails.UseCompatibleStateImageBehavior = false;
            lv_Emails.View = View.Details;
            lv_Emails.SelectedIndexChanged += lv_Emails_SelectedIndexChanged;
            // 
            // From
            // 
            From.Text = "From";
            From.Width = 360;
            // 
            // Time
            // 
            Time.Text = "Time";
            Time.Width = 360;
            // 
            // btn_Read
            // 
            btn_Read.Location = new Point(37, 41);
            btn_Read.Name = "btn_Read";
            btn_Read.Size = new Size(232, 34);
            btn_Read.TabIndex = 5;
            btn_Read.Text = "Đọc các email đóng góp";
            btn_Read.UseVisualStyleBackColor = true;
            btn_Read.Click += btn_Read_Click;
            // 
            // btn_InsertFoods
            // 
            btn_InsertFoods.Location = new Point(528, 41);
            btn_InsertFoods.Name = "btn_InsertFoods";
            btn_InsertFoods.Size = new Size(232, 34);
            btn_InsertFoods.TabIndex = 6;
            btn_InsertFoods.Text = "Đưa dữ liệu vào db";
            btn_InsertFoods.UseVisualStyleBackColor = true;
            btn_InsertFoods.Click += btn_InsertFoods_Click;
            // 
            // btn_Random
            // 
            btn_Random.Location = new Point(842, 41);
            btn_Random.Name = "btn_Random";
            btn_Random.Size = new Size(171, 98);
            btn_Random.TabIndex = 7;
            btn_Random.Text = "RANDOM";
            btn_Random.UseVisualStyleBackColor = true;
            btn_Random.Click += btn_Random_Click;
            // 
            // picB_FoodImage
            // 
            picB_FoodImage.Location = new Point(821, 181);
            picB_FoodImage.Name = "picB_FoodImage";
            picB_FoodImage.Size = new Size(210, 195);
            picB_FoodImage.SizeMode = PictureBoxSizeMode.StretchImage;
            picB_FoodImage.TabIndex = 8;
            picB_FoodImage.TabStop = false;
            // 
            // lb_FoodName
            // 
            lb_FoodName.AutoSize = true;
            lb_FoodName.Location = new Point(860, 402);
            lb_FoodName.Name = "lb_FoodName";
            lb_FoodName.Size = new Size(59, 25);
            lb_FoodName.TabIndex = 9;
            lb_FoodName.Text = "label1";
            // 
            // lb_ContributorName
            // 
            lb_ContributorName.AutoSize = true;
            lb_ContributorName.Location = new Point(860, 450);
            lb_ContributorName.Name = "lb_ContributorName";
            lb_ContributorName.Size = new Size(59, 25);
            lb_ContributorName.TabIndex = 10;
            lb_ContributorName.Text = "label2";
            // 
            // Bai5
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1077, 502);
            Controls.Add(lb_ContributorName);
            Controls.Add(lb_FoodName);
            Controls.Add(picB_FoodImage);
            Controls.Add(btn_Random);
            Controls.Add(btn_InsertFoods);
            Controls.Add(btn_Read);
            Controls.Add(lv_Emails);
            Name = "Bai5";
            Text = "Bai5";
            ((System.ComponentModel.ISupportInitialize)picB_FoodImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView lv_Emails;
        private ColumnHeader From;
        private ColumnHeader Time;
        private Button btn_Read;
        private Button btn_InsertFoods;
        private Button btn_Random;
        private PictureBox picB_FoodImage;
        private Label lb_FoodName;
        private Label lb_ContributorName;
    }
}