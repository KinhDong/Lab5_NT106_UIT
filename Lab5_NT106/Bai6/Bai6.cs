using MailKit;
using MailKit.Net.Imap;
using System;
using System.Text;

namespace Lab5_NT106.Bai6
{
    public partial class Bai6 : Form
    {
        public static ImapClient imapClient;
        public Bai6()
        {
            InitializeComponent();

            imapClient = new ImapClient();
        }

        bool Login(string email, string password)
        {
            try
            {
                imapClient.Connect("imap.gmail.com", 993, true);
                imapClient.Authenticate(email, password);
                MessageBox.Show("Đăng nhập thành công!");
                return true;
            }

            catch
            {
                MessageBox.Show("Đăng nhập thất bại!");
                return false;
            }
        }

        void Logout()
        {
            try
            {
                if (!imapClient.IsAuthenticated)
                {
                    throw new Exception("Chưa đăng nhập!");
                }

                imapClient.Disconnect(true);
                lv_Emails.Items.Clear();
                MessageBox.Show("Đăng xuất thành công!");
            }

            catch
            {
                MessageBox.Show("Đăng xuất thất bại!");
            }
        }

        // Đưa emails lên Listview
        async Task LoadEmails(string email)
        {
            try
            {
                if (!imapClient.IsAuthenticated)
                {
                    throw new Exception("Chưa đăng nhập!");
                }

                var box = imapClient.Inbox;
                await box.OpenAsync(MailKit.FolderAccess.ReadWrite);
                var summaries = await box.FetchAsync(
                    0, -1,
                    MessageSummaryItems.Envelope | MessageSummaryItems.InternalDate
                );

                lv_Emails.Items.Clear();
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

                MessageBox.Show("Tải emails thành công!");
            }

            catch
            {
                MessageBox.Show("Tải emails thất bại!");
            }
        }

        async Task ReadMail(string email, UniqueId uid)
        {
            try
            {
                if (!imapClient.IsAuthenticated)
                {
                    throw new Exception("Chưa đăng nhập!");
                }
                if (lv_Emails.SelectedItems.Count == 0)
                    return;

                // Đọc email theo uid
                var box = imapClient.Inbox;
                var message = await box.GetMessageAsync(uid);
                var body = new StringBuilder();
                body.AppendLine("From: " + message.From.ToString());
                body.AppendLine("Date: " + message.Date.LocalDateTime.ToString("dd/MM/yyyy HH:mm"));
                body.AppendLine("Subject: " + message.Subject);
                body.AppendLine();
                body.AppendLine(message.TextBody);
                MessageBox.Show(body.ToString(), "Nội dung email");
            }
            catch
            {
                MessageBox.Show("Đọc email thất bại!");
            }
        }

        private async void btn_Login_Click(object sender, EventArgs e)
        {
            string email = tb_Email.Text.Trim();
            string password = tb_Password.Text.Trim();
            bool loginSuccess = Login(email, password);
            if (!loginSuccess)
                return;

            await LoadEmails(email);
            btn_Login.Enabled = false;
            btn_Logout.Enabled = true;
            btn_Refresh.Enabled = true;
            btn_Compose.Enabled = true;
        }

        private void btn_Logout_Click(object sender, EventArgs e)
        {
            Logout();
            btn_Login.Enabled = true;
            btn_Logout.Enabled = false;
            btn_Refresh.Enabled = false;
            btn_Compose.Enabled = false;
        }

        private async void btn_Refresh_Click(object sender, EventArgs e)
        {
            await LoadEmails(tb_Email.Text.Trim());
        }

        private async void lv_Emails_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lv_Emails.SelectedItems.Count == 0)
                return;
            var selectedItems = lv_Emails.SelectedItems;
            if (selectedItems.Count > 0)
            {
                var uid = imapClient.Inbox.Fetch(0, -1, MessageSummaryItems.UniqueId)
                            .ElementAt(selectedItems[0].Index).UniqueId;
                await ReadMail(tb_Email.Text.Trim(), uid);
            }
        }

        private void btn_Compose_Click(object sender, EventArgs e)
        {
            if (!imapClient.IsAuthenticated)
            {
                MessageBox.Show("Chưa đăng nhập!");
                return;
            }
            var composeMailForm = new ComposeMail(
                tb_Email.Text.Trim(), 
                tb_Password.Text.Trim());

            composeMailForm.Show();
        }
    }
}
