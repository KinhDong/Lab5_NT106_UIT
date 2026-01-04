using System.Net.Mail;

namespace Lab5_NT106.Bai6
{
    public partial class ComposeMail : Form
    {
        string emailSender;
        string passwordSender;
        public ComposeMail(string email, string password)
        {
            InitializeComponent();

            tb_From.Text = email;
            emailSender = email;
            passwordSender = password;
        }

        async Task SendEmail(MailMessage mailMessage)
        {
            try
            {
                var smtpClient = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new System.Net.NetworkCredential(
                        emailSender,
                        passwordSender
                        ),
                    EnableSsl = true
                };

                await smtpClient.SendMailAsync(mailMessage);
                MessageBox.Show("Gửi email thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gửi email thất bại! " + ex.Message);
            }
        }

        // Đính kèm file
        private void btn_Attach_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Chọn file để đính kèm";
            openFileDialog.Filter = "All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                lv_Attachments.Items.Add(openFileDialog.FileName);
            }
        }

        private async void btn_Send_Click(object sender, EventArgs e)
        {
            var mailMessage = new MailMessage();
            mailMessage.From = new MailAddress(emailSender);
            mailMessage.To.Add(tb_To.Text);
            mailMessage.Subject = tb_Subject.Text;
            mailMessage.Body = rtb_Body.Text;

            // Thêm các file đính kèm
            foreach (ListViewItem item in lv_Attachments.Items)
            {
                var attachment = new Attachment(item.Text);
                mailMessage.Attachments.Add(attachment);
            }

            await SendEmail(mailMessage);

            // Reset form
            tb_To.Text = "";
            tb_Subject.Text = "";
            rtb_Body.Text = "";
            lv_Attachments.Items.Clear();
        }
    }
}
