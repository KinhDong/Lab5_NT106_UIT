namespace Lab5_NT106
{
    public partial class AppPassword : Form
    {
        public static string YourEmail {  get; set; }
        public static string YourPassword { get; set; }
        public AppPassword()
        {
            InitializeComponent();
        }

        private void tb_Confirm_Click(object sender, EventArgs e)
        {
            string email = tb_Email.Text.Trim();
            string password = tb_Password.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
            }

            YourEmail = email;
            YourPassword = password;

            this.Close();            
        }
    }
}
