using System.Data;
using System.Text;
using MailKit;
using MailKit.Net.Imap;
using Microsoft.Data.Sqlite;

namespace Lab5_NT106.Bai5
{
    public partial class Bai5 : Form
    {
        string connectionString = @"Data Source=..\..\..\Bai5\FOODS.db";
        List<Food> foods;

        ImapClient imapClient;
        Dictionary<MailKit.UniqueId, MimeKit.MimeMessage> emails;
        public Bai5()
        {
            InitializeComponent();

            foods = new();
            GetAllFoods();

            imapClient = new();
            imapClient.Connect("imap.gmail.com", 993, true);
            imapClient.Authenticate(AppPassword.YourEmail, AppPassword.YourPassword);

            emails = new();
        }

        // Lấy dữ liệu từ db
        public void GetAllFoods()
        {
            try
            {
                foods.Clear();
                using var conn = new SqliteConnection(connectionString);
                conn.Open();

                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT FoodName, FoodImageUrl, ContributorName FROM FOODS";

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    foods.Add(new Food
                    {
                        FoodName = reader.GetString(0),
                        FoodImageUrl = reader.GetString(1),
                        ContributorName = reader.GetString(2)
                    });
                }

                MessageBox.Show("Lấy dữ liệu thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy dữ liệu: " + ex.Message);
            }
        }

        void InsertFood(Food food)
        {
            using var conn = new SqliteConnection(connectionString);
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText =
                    @"
                INSERT INTO FOODS (FoodName, FoodImageUrl, ContributorName)
                VALUES ($name, $image, $contributor)
            ";

            cmd.Parameters.AddWithValue("$name", food.FoodName);
            cmd.Parameters.AddWithValue("$contributor", food.FoodImageUrl);
            cmd.Parameters.AddWithValue("$image", food.ContributorName);

            cmd.ExecuteNonQuery();

            foods.Add(food);
        }

        private void lv_Emails_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lv_Emails.SelectedItems.Count == 0)
                return;

            // Đọc email khi chọn
            var selectedItems = lv_Emails.SelectedItems;
            var body = new StringBuilder();
            if (selectedItems.Count > 0)
            {
                var uid = emails.Keys.ElementAt(selectedItems[0].Index);
                var email = emails[uid];
                body.AppendLine("From: " + email.From.ToString());
                body.AppendLine("Date: " + email.Date.LocalDateTime.ToString("dd/MM/yyyy HH:mm"));
                body.AppendLine("Subject: " + email.Subject);
                body.AppendLine();
                body.AppendLine(email.TextBody);
                MessageBox.Show(body.ToString(), "Nội dung email");
            }
        }


        private async void btn_Read_Click(object sender, EventArgs e)
        {
            await readMails();
        }

        // Đọc các email có title = Đóng góp món ăn
        async Task readMails()
        {
            try
            {
                var inbox = imapClient.Inbox;
                await inbox.OpenAsync(MailKit.FolderAccess.ReadWrite);
                var query = MailKit.Search.SearchQuery.SubjectContains("Đóng góp món ăn").And(MailKit.Search.SearchQuery.NotSeen);
                var uids = await inbox.SearchAsync(query);
                foreach (var uid in uids)
                {
                    if (emails.ContainsKey(uid))
                        continue;

                    var message = await inbox.GetMessageAsync(uid);
                    emails.Add(uid, message);
                }

                // Hiện thị email lên listview
                foreach (var kv in emails.Reverse())
                {
                    var message = kv.Value;
                    string from = message.From.ToString();
                    string time = message.Date.LocalDateTime.ToString("dd/MM/yyyy HH:mm");
                    // From
                    var item = new ListViewItem(from);
                    // Time
                    item.SubItems.Add(time);
                    lv_Emails.Items.Add(item);
                }

                MessageBox.Show("Đã đọc xong email!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}");
            }
        }

        private void btn_InsertFoods_Click(object sender, EventArgs e)
        {
            InsertFoodsFromEmails();
        }

        // Đưa dữ liệu vào db
        void InsertFoodsFromEmails()
        {
            if (emails.Count == 0)
            {
                MessageBox.Show("Chưa có email nào để đưa vào db!");
                return;
            }

            while (emails.Count > 0)
            {
                var kv = emails.First();
                var message = kv.Value;
                var lines = message.TextBody.Split(';');

                var food = new Food
                {
                    FoodName = lines.Length > 0 ? lines[0].Trim() : "Unknown",
                    FoodImageUrl = lines.Length > 1 ? lines[1].Trim() : "",
                    ContributorName = message.From.ToString()
                };

                InsertFood(food);

                // Đánh dấu đã đọc
                imapClient.Inbox.AddFlags(kv.Key, MailKit.MessageFlags.Seen, true);
                // Xoá khỏi danh sách email
                emails.Remove(kv.Key);
            }

            lv_Emails.Items.Clear();
            MessageBox.Show("Đã đưa dữ liệu vào db!");
        }

        private async void btn_Random_Click(object sender, EventArgs e)
        {
            if (foods.Count == 0)
            {
                MessageBox.Show("Chưa có món ăn nào trong db!");
                return;
            }

            var random = new Random();
            var food = foods[random.Next(foods.Count)];

            lb_FoodName.Text = food.FoodName;
            lb_ContributorName.Text = "Đóng góp bởi: " + food.ContributorName;
            try
            {
                using var httpClient = new HttpClient();
                var imageBytes = await httpClient.GetByteArrayAsync(food.FoodImageUrl);
                using var ms = new MemoryStream(imageBytes);
                picB_FoodImage.Image = Image.FromStream(ms);
            }
            catch
            {
                picB_FoodImage.Image = null;
            }
        }
    }
}
