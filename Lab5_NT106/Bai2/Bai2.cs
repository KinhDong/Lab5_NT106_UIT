using MailKit;
using MailKit.Net.Imap;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;


namespace Lab5_NT106.Bai2
{
    public partial class Bai2 : Form
    {
        public Bai2()
        {
            InitializeComponent();

            tb_Email.Text = AppPassword.YourEmail ?? "";
        }

        private async void btn_Read_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(AppPassword.YourEmail))
                MessageBox.Show("Chưa set email và app password!");

            await readMail(AppPassword.YourEmail, AppPassword.YourPassword);            
        }

        private async Task readMail(string email, string appPassword)
        {
            try
            {
                lv_Emails.Items.Clear();

                using var client = new ImapClient();
                await client.ConnectAsync("imap.gmail.com", 993, true);
                await client.AuthenticateAsync(email, appPassword);

                var inbox = client.Inbox;
                await inbox.OpenAsync(FolderAccess.ReadOnly);

                var summaries = await inbox.FetchAsync(
                    0, -1,
                    MessageSummaryItems.Envelope | MessageSummaryItems.InternalDate
                );

                foreach (var s in summaries.Reverse())
                {
                    string subject = s.Envelope.Subject ?? "(No subject)";
                    string from = s.Envelope.From?.ToString() ?? "";
                    string time = (s.InternalDate ?? DateTimeOffset.Now)
                                    .LocalDateTime
                                    .ToString("dd/MM/yyyy HH:mm");

                    // Subject
                    var item = new ListViewItem(subject);
                    // From
                    item.SubItems.Add(from);
                    // Time
                    item.SubItems.Add(time);

                    lv_Emails.Items.Add(item);
                }

                await client.DisconnectAsync(true);
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đọc email: {ex.Message}");
            }
        }
    }
}
