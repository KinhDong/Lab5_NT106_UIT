using MailKit.Net.Pop3;
using MimeKit;

namespace Lab5_NT106.Bai3
{
    public partial class Bai3 : Form
    {
        public Bai3()
        {
            InitializeComponent();
        }

        private async void btn_Read_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(AppPassword.YourEmail))
                MessageBox.Show("Chưa set email và app password!");

            await readMails(AppPassword.YourEmail, AppPassword.YourPassword);
        }

        private async Task readMails(string email, string appPassword)
        {
            try
            {
                lv_Emails.Items.Clear();

                using var client = new Pop3Client();

                await client.ConnectAsync("pop.gmail.com", 995, true);
                await client.AuthenticateAsync(email, appPassword);

                int count = client.Count;

                for (int i = count - 1; i >= 0; i--)
                {
                    MimeMessage msg = await client.GetMessageAsync(i);

                    string subject = msg.Subject ?? "(No subject)";
                    string from = msg.From.ToString();
                    string time = msg.Date.LocalDateTime
                                        .ToString("dd/MM/yyyy HH:mm");

                    var item = new ListViewItem(subject);
                    item.SubItems.Add(from);
                    item.SubItems.Add(time);

                    lv_Emails.Items.Add(item);
                }

                await client.DisconnectAsync(true);
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}");
            }
        }
    }
}
