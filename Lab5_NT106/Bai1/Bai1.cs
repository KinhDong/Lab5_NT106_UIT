using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Lab5_NT106.Bai1
{
    public partial class Bai1 : Form
    {

        public Bai1()
        {
            InitializeComponent();

            tb_From.Text = AppPassword.YourEmail;
        }

        private async void btn_Send_Click(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(tb_From.Text))
                {
                    throw new Exception("Chưa set email và app password");
                }

                string From = AppPassword.YourEmail;
                string To = tb_To.Text.Trim();

                if (String.IsNullOrEmpty(To)) 
                {
                    throw new Exception("Nhập người nhận!");
                }

                string Subject = tb_Subject.Text.Trim();
                string Body = rtb_Body.Text;

                MailMessage mailMessage = new MailMessage();
                mailMessage.From = new MailAddress(From);
                mailMessage.To.Add(To);
                mailMessage.Subject = Subject;
                mailMessage.Body = Body;

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential(
                    From,
                    AppPassword.YourPassword
                    ),
                    EnableSsl = true
                };

                await smtp.SendMailAsync(mailMessage);
                MessageBox.Show("Gửi mail thành công!");
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}");
            }
        }
    }
}
